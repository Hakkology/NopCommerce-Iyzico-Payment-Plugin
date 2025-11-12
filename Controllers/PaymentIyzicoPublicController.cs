using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Payments.Iyzico.Models.Response;
using Nop.Plugin.Payments.Iyzico.Models.Shared;
using Nop.Plugin.Payments.Iyzico.Services;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Payments.Iyzico.Controllers;

public class PaymentIyzicoPublicController : BasePaymentController
{
    private readonly ILogger _logger;
    private readonly IOrderService _orderService;
    private readonly IIyzicoPaymentService _iyzicoPaymentService;
    private readonly IIyzicoSettingsService _iyzicoSettingsService;
    private readonly IWorkContext _workContext;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IOrderProcessingService _orderProcessingService;
    private readonly IOrderTotalCalculationService _orderTotalCalculationService;

    public PaymentIyzicoPublicController(
        IIyzicoPaymentService iyzicoPaymentService,
        IIyzicoSettingsService iyzicoSettingsService,
        IOrderService orderService,
        ILogger logger,
        IWorkContext workContext,
        IShoppingCartService shoppingCartService,
        IOrderProcessingService orderProcessingService,
        IOrderTotalCalculationService orderTotalCalculationService)
    {
        _orderService = orderService;
        _logger = logger;
        _iyzicoPaymentService = iyzicoPaymentService;
        _iyzicoSettingsService = iyzicoSettingsService;
        _workContext = workContext;
        _shoppingCartService = shoppingCartService;
        _orderProcessingService = orderProcessingService;
        _orderTotalCalculationService = orderTotalCalculationService;
    }

    [HttpGet]
    [IgnoreAntiforgeryToken]
    /// <summary>
    /// Kontrol et, get mi post mu, ona göre httppost silinebilir.
    /// </summary>
    public async Task<IActionResult> OkHandler(Guid orderGuid)
    {
        await _logger.InformationAsync("iyzico OkHandler çağrıldı");

        var order = await _orderService.GetOrderByGuidAsync(orderGuid);

        if (order != null)
        {
            await _logger.InformationAsync($"iyzico OkHandler - Sipariş bulundu: {order.Id}");
            var href = Url.RouteUrl("OrderDetails", new { orderId = order.Id });
            await _logger.InformationAsync("iyzico OkHandler - Yönlendirilecek adres: " + href);

            return Redirect(href!);
        }

        await _logger.InformationAsync("iyzico OkHandler - Sipariş bulunamadı, anasayfaya yönlendiriliyor");
        return Redirect("/");
    }

    [HttpGet]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> FailHandler(Guid orderGuid, string? fail_message = null)
    {
        await _logger.WarningAsync($"iyzico FailHandler çağrıldı. Mesaj: {fail_message}");

        var order = await _orderService.GetOrderByGuidAsync(orderGuid);
        if (order != null)
        {
            return RedirectToRoute("OrderDetails", new { orderId = order.Id });
        }

        return RedirectToRoute("Homepage");
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Callback(
        [FromForm] string paymentId,
        [FromForm] string conversationId,
        [FromForm] string conversationData)
    {
        await _logger.InformationAsync(
            $"[Iyzico] Callback started. paymentId={paymentId}, conversationId={conversationId}");

        if (!Guid.TryParse(conversationId, out var orderGuid))
        {
            await _logger.WarningAsync($"[Iyzico] Callback - conversationId geçersiz GUID formatında: {conversationId}");
            return RedirectToRoute("ShoppingCart");
        }

        var order = await _orderService.GetOrderByGuidAsync(orderGuid);
        if (order == null)
        {
            await _logger.WarningAsync($"[Iyzico] Callback - Sipariş bulunamadı. conversationId={conversationId}");
            return RedirectToRoute("ShoppingCart");
        }

        var status = string.IsNullOrEmpty(order.AuthorizationTransactionCode)
            ? "failed"
            : order.AuthorizationTransactionCode;

        if (!string.Equals(paymentId, order.AuthorizationTransactionId, StringComparison.OrdinalIgnoreCase))
        {
            await _logger.WarningAsync(
                $"[Iyzico] Callback - PaymentId eşleşmiyor. Beklenen={order.AuthorizationTransactionId}, Gelen={paymentId}");
            return RedirectToRoute("ShoppingCart");
        }

        var confirm = await _iyzicoPaymentService.ConfirmPaymentSecure3DAsync(paymentId, conversationId, conversationData);

        if (confirm.Status == "success")
        {
            await _iyzicoPaymentService.CompletePaymentProcessAsync(
                order,
                merchantOid: paymentId ?? order.AuthorizationTransactionId ?? "unknown",
                status: status,
                totalAmount: order.OrderTotal.ToString("0.00", CultureInfo.InvariantCulture)
            );
        }

        await _logger.InformationAsync(
            $"[Iyzico] Callback alındı. OrderId={order.Id}, Status={status}, PaymentId={paymentId}");

        if (status.Equals("success", StringComparison.OrdinalIgnoreCase))
            return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });

        return RedirectToRoute("ShoppingCart");
    }

    [HttpGet]
    public async Task<IActionResult> GetInstallmentsByBin(string bin)
    {
        if (string.IsNullOrEmpty(bin) || bin.Length < 6)
            return Json(new { success = false, error = "BIN geçersiz" });

        var response = await _iyzicoPaymentService.GetInstallmentRatesAsync(bin);

        if (response?.InstallmentDetails == null)
            return Json(new { success = false, error = "Sonuç yok" });

        var details = response.InstallmentDetails
            .Select(d => new
            {
                binNumber = d.BinNumber,
                bankName = d.BankName,
                installmentPrices = d.InstallmentPrices.Select(p => new
                {
                    installmentNumber = p.InstallmentNumber,
                    installmentPrice = p.InstallmentPrice,
                    totalPrice = p.TotalPrice
                })
            });

        return Json(new { success = true, details });
    }


    [HttpGet]
    public async Task<IActionResult> GetAllInstallments()
    {
        var response = await _iyzicoPaymentService.GetInstallmentRatesAsync();
        var list = new List<InstallmentDto>();

        if (response?.InstallmentDetails == null)
            return new JsonResult(list);

        foreach (var detail in response.InstallmentDetails)
        {
            var dto = new InstallmentDto
            {
                BankName = detail.BankName
            };

            foreach (var price in detail.InstallmentPrices)
            {
                dto.Rates.Add(new InstallmentRate
                {
                    InstallmentNumber = price.InstallmentNumber,
                    Rate = price.TotalPrice / detail.Price
                });
            }

            list.Add(dto);
        }

        return new JsonResult(list);
    }
}