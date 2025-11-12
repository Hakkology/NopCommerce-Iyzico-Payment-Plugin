using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Http;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.Iyzico.Components;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Plugin.Payments.Iyzico.Models.Shared;
using Nop.Plugin.Payments.Iyzico.Services;
using Nop.Plugin.Payments.Iyzico.Validators;
using Nop.Services.Cms;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Payments.Iyzico;
public class IyzicoPaymentProcessor : BasePlugin, IPaymentMethod, IWidgetPlugin
{
    private readonly IIyzicoSettingsService _iyzicoSettingsService;
    private readonly IIyzicoPaymentService _iyzicoPaymentService;
    private readonly IIyzicoLocalizationService _iyzicoLocalizationService;
    private readonly IPluginManager<IPlugin> _pluginManager;    
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IWebHelper _webHelper;
    private readonly IOrderService _orderService;
    private readonly IOrderTotalCalculationService _orderTotalCalculationService;
    private readonly ILocalizationService _localizationService;
    private readonly ILogger _logger;

    public IyzicoPaymentProcessor(
        IIyzicoSettingsService iyzicoSettingsService,
        IWebHelper webHelper,
        IHttpContextAccessor httpContextAccessor,
        IIyzicoPaymentService iyzicoPaymentService,
        IPluginManager<IPlugin> pluginManager,
        IOrderService orderService,
        IOrderTotalCalculationService orderTotalCalculationService,
        IIyzicoLocalizationService iyzicoLocalizationService,
        ILocalizationService localizationService,
        ILogger logger)
    {
        _webHelper = webHelper;
        _httpContextAccessor = httpContextAccessor;
        _iyzicoSettingsService = iyzicoSettingsService;
        _iyzicoPaymentService = iyzicoPaymentService;
        _pluginManager = pluginManager;
        _orderService = orderService;
        _orderTotalCalculationService = orderTotalCalculationService;
        _iyzicoLocalizationService = iyzicoLocalizationService;
        _localizationService = localizationService;
        _logger = logger;
    }

    /// <summary>
    /// Gets a value indicating whether capture is supported
    /// </summary>
    public bool SupportCapture => false;

    /// <summary>
    /// Gets a value indicating whether partial refund is supported
    /// </summary>
    public bool SupportPartiallyRefund => true;

    /// <summary>
    /// Gets a value indicating whether refund is supported
    /// </summary>
    public bool SupportRefund => true;

    /// <summary>
    /// Gets a value indicating whether void is supported
    /// </summary>
    public bool SupportVoid => false;

    /// <summary>
    /// Gets a recurring payment type of payment method
    /// </summary>
    public RecurringPaymentType RecurringPaymentType => RecurringPaymentType.NotSupported;

    /// <summary>
    /// Gets a payment method type
    /// </summary>
    public PaymentMethodType PaymentMethodType => _paymentMethodType;

    /// <summary>
    /// Kredi kartı bilgilerini atlamak için ödeme sayfası
    /// </summary>
    public bool SkipPaymentInfo => false;

    public bool HideInWidgetList => false;

    private PaymentMethodType _paymentMethodType = PaymentMethodType.Redirection;

    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/{IyzicoDefaults.ControllerName}/Configure";
    }

    /// <summary>
    /// Yükleme sırasında çağrılır.
    /// </summary>
    /// <returns></returns>
    public override async Task InstallAsync()
    {
        await base.InstallAsync();
        await _iyzicoSettingsService.InstallSettingsAsync();
        await _iyzicoLocalizationService.IyzicoUpdateLocalizationAsync();
    }

    public override async Task UninstallAsync()
    {
        await _iyzicoSettingsService.UninstallSettingsAsync();
        await _iyzicoLocalizationService.IyzicoDeleteLocalizationAsync();
        await base.UninstallAsync();
    }



    public Task<string> GetPaymentMethodDescriptionAsync()
    {
        return Task.FromResult("Iyzico Ödeme");
    }

    public Type GetPublicViewComponent()
    {
        return typeof(IyzicoPaymentInfoViewComponent);
    }

    public Task<bool> HidePaymentMethodAsync(IList<ShoppingCartItem> cart)
    {
        return Task.FromResult(false);
    }

    public async Task<IList<string>> ValidatePaymentFormAsync(IFormCollection form)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();  
        var warnings = new List<string>();

        var model = new IyzicoPaymentCardInfo
        {
            CardholderName = form["CardholderName"],
            CardNumber = form["CardNumber"],
            CardCode = form["CardCode"],
            ExpireMonth = form["ExpireMonth"],
            ExpireYear = form["ExpireYear"],
            Installment = form["Installment"]
        };

        if (!settings.TestMode)
        {
            var validator = new PaymentInfoValidator(_localizationService);
            var validationResult = await validator.ValidateAsync(model);

            if (!validationResult.IsValid)
                warnings.AddRange(validationResult.Errors.Select(error => error.ErrorMessage));
        }

        return warnings;
    }

    /// <summary>
    /// Bu metod ödeme kart bilgilerini form koleksiyonundan alır.
    /// </summary>
    /// <param name="form"></param>
    /// <returns></returns>
    public Task<ProcessPaymentRequest> GetPaymentInfoAsync(IFormCollection form)
    {
        var request = new ProcessPaymentRequest
        {
            CreditCardName = form["CardholderName"],
            CreditCardNumber = form["CardNumber"],
            CreditCardExpireMonth = int.TryParse(form["ExpireMonth"], out var month) ? month : 0,
            CreditCardExpireYear = int.TryParse(form["ExpireYear"], out var year) ? year : 0,
            CreditCardCvv2 = form["CardCode"]
        };

        var installment = form.ContainsKey("Installment") && !string.IsNullOrEmpty(form["Installment"])
            ? form["Installment"].ToString()
            : "1";

        request.CustomValues.Add("IyzicoInstallment", installment);

        return Task.FromResult(request);
    }

    public async Task<ProcessPaymentResult> ProcessPaymentAsync(ProcessPaymentRequest processPaymentRequest)
    {
        var result = new ProcessPaymentResult
        {
            NewPaymentStatus = PaymentStatus.Pending
        };

        var cardInfo = new IyzicoPaymentCardInfo
        {
            CardholderName = processPaymentRequest.CreditCardName,
            CardNumber = processPaymentRequest.CreditCardNumber,
            ExpireMonth = processPaymentRequest.CreditCardExpireMonth.ToString(),
            ExpireYear = processPaymentRequest.CreditCardExpireYear.ToString(),
            CardCode = processPaymentRequest.CreditCardCvv2,
            Installment = processPaymentRequest.CustomValues.TryGetValue("IyzicoInstallment", out var ins)
                ? ins.ToString()
                : "0"
        };

        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var paymentResponse = await _iyzicoPaymentService.ProcessPaymentAsync(processPaymentRequest, cardInfo);
        var order = await _orderService.GetOrderByGuidAsync(processPaymentRequest.OrderGuid);

        //await _logger.InformationAsync($"[Iyzico] ProcessPayment started. Installment={cardInfo.Installment}, Non3D={settings.Non3D}");

        if (paymentResponse == null || paymentResponse.Status != "success" || string.IsNullOrEmpty(paymentResponse.PaymentId))
        {
            result.AddError(paymentResponse?.ErrorMessage ?? "Ödeme başarısız.");
            return result;
        }

        result.AuthorizationTransactionId = paymentResponse.PaymentId;
        result.AuthorizationTransactionCode = paymentResponse.Status;

        if (settings.Non3D)
        {           
            result.NewPaymentStatus = PaymentStatus.Paid;
        }
        else
        {
            if (!string.IsNullOrEmpty(paymentResponse.ThreeDSHtmlContent))
            {
                var html = Encoding.UTF8.GetString(Convert.FromBase64String(paymentResponse.ThreeDSHtmlContent));
                result.AuthorizationTransactionResult = html;
                //await _logger.InformationAsync($"[Iyzico] 3DS HTML content eklendi. Length={html.Length}");
            }

            result.NewPaymentStatus = PaymentStatus.Pending;

        }

        if (!string.IsNullOrEmpty(paymentResponse.ErrorMessage))
            result.AddError(paymentResponse.ErrorMessage);
        
        return result;
    }

    public async Task PostProcessPaymentAsync(PostProcessPaymentRequest postProcessPaymentRequest)
    {
        var order = postProcessPaymentRequest.Order;
        var settings = await _iyzicoSettingsService.GetSettingsAsync();

        if (settings.Non3D)
        {
            var authCode = string.IsNullOrEmpty(order.AuthorizationTransactionCode)
            ? "failed"
            : order.AuthorizationTransactionCode;

            await _iyzicoPaymentService.CompletePaymentProcessAsync(
                order,
                order.AuthorizationTransactionId,
                authCode,
                totalAmount: order.OrderTotal.ToString("0.00", CultureInfo.InvariantCulture));

            return;
        }
        else
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
                return;

            if (string.IsNullOrEmpty(order.AuthorizationTransactionResult))
            {
                await _logger.ErrorAsync("Iyzico: AuthorizationTransactionResult boş geldi.");
                _webHelper.IsPostBeingDone = true;
                httpContext.Response.Redirect($"{_webHelper.GetStoreLocation()}cart", permanent: false);
                return;
            }

            // Redirect URL geldiyse
            if (order.AuthorizationTransactionResult.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                _webHelper.IsPostBeingDone = true;
                httpContext.Response.Redirect(order.AuthorizationTransactionResult, permanent: false);
                return;
            }

            _webHelper.IsPostBeingDone = true;
            httpContext.Response.ContentType = "text/html; charset=utf-8";
            await httpContext.Response.WriteAsync(order.AuthorizationTransactionResult);
        }
    }

    public async Task<RefundPaymentResult> RefundAsync(RefundPaymentRequest refundPaymentRequest)
    {
        var result = new RefundPaymentResult();

        try
        {
            var refundResponse = await _iyzicoPaymentService.ProcessPaymentRefundAsync(
                refundPaymentRequest.Order.AuthorizationTransactionId,
                refundPaymentRequest.AmountToRefund
            );

            if (refundResponse.Status?.Equals("success", StringComparison.OrdinalIgnoreCase) == true)
            {
                await _iyzicoPaymentService.CompletePaymentProcessAsync(
                    refundPaymentRequest.Order,
                    merchantOid: refundPaymentRequest.Order.AuthorizationTransactionId,
                    status: "refunded",
                    refundAmount: refundPaymentRequest.AmountToRefund.ToString("F2"),
                    isPartialRefund: refundPaymentRequest.IsPartialRefund);

                result.NewPaymentStatus = PaymentStatus.Refunded;
            }
            else
            {
                result.AddError("Iyzico refund başarısız: " + refundResponse.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            result.AddError("Refund işleminde hata: " + ex.Message);
            await _logger.ErrorAsync($"[Iyzico] RefundAsync hata: {ex.Message}", ex);
        }

        return result;
    }

    public Task<bool> CanRePostProcessPaymentAsync(Order order)
    {
        // Tekrar yönlendirme mantıksal olarak mümkün (örn. müşteri ödemeyi yarıda kesti).
        // Minimum koşul: sipariş hala ödenmemiş olmalı, bir de 5 saniye bekleme ekledim.
        if ((DateTime.UtcNow - order.CreatedOnUtc).TotalSeconds < 5)
            return Task.FromResult(false);

        return Task.FromResult(order != null && order.PaymentStatus == PaymentStatus.Pending);
    }

    /// <summary>
    /// iyzico için cancel olacak mı ?
    /// </summary>
    /// <param name="voidPaymentRequest"></param>
    /// <returns></returns>
    public Task<VoidPaymentResult> VoidAsync(VoidPaymentRequest voidPaymentRequest)
    {
        return Task.FromResult(new VoidPaymentResult { Errors = new List<string> { "Void not supported" } });

        //var result = new VoidPaymentResult();

        //try
        //{
        //    var order =  voidPaymentRequest.Order;
        //    if (string.IsNullOrEmpty(order.AuthorizationTransactionId))
        //    {
        //        result.AddError("Iyzico paymentId (AuthorizationTransactionId) boş.");
        //        return result;
        //    }

        //    var cancelResponse = await _iyzicoPaymentService.ProcessPaymentCancelAsync(order.AuthorizationTransactionId);

        //    if (cancelResponse != null && cancelResponse.Status?.Equals("success", StringComparison.OrdinalIgnoreCase) == true)
        //    {
        //        await _iyzicoPaymentService.CompletePaymentProcessAsync(
        //            order,
        //            merchantOid: order.AuthorizationTransactionId,
        //            status: "failed",
        //            failReason: "Ödeme Satıcı tarafından iptal edilmiştir."
        //        );

        //        result.NewPaymentStatus = PaymentStatus.Voided;
        //    }
        //    else
        //    {
        //        result.AddError("Iyzico cancel başarısız: " + cancelResponse.ErrorMessage);
        //    }
        //}
        //catch (Exception ex)
        //{
        //    result.AddError("Void işleminde hata: " + ex.Message);
        //    await _logger.ErrorAsync($"[Iyzico] VoidAsync hata: {ex.Message}", ex);
        //}

        //return result;
    }

    public Task<ProcessPaymentResult> ProcessRecurringPaymentAsync(ProcessPaymentRequest processPaymentRequest)
    {
        return Task.FromResult(new ProcessPaymentResult { Errors = new List<string> { "Recurring payment not supported" } });
    }

    public Task<CancelRecurringPaymentResult> CancelRecurringPaymentAsync(CancelRecurringPaymentRequest cancelPaymentRequest)
    {
        return Task.FromResult(new CancelRecurringPaymentResult { Errors = new List<string> { "Recurring payment not supported" } });
    }

    public async Task<decimal> GetAdditionalHandlingFeeAsync(IList<ShoppingCartItem> cart)
    {
        return await _orderTotalCalculationService.CalculatePaymentAdditionalFeeAsync(cart, 0, false);
    }


    /// <summary>
    /// paytr için capture işlemi desteklenmiyor
    /// </summary>
    /// <param name="capturePaymentRequest"></param>
    /// <returns></returns>
    public Task<CapturePaymentResult> CaptureAsync(CapturePaymentRequest capturePaymentRequest)
    {
        return Task.FromResult(new CapturePaymentResult { Errors = new List<string> { "Capture not supported" } });
    }

    public Task<IList<string>> GetWidgetZonesAsync()
    {
        return Task.FromResult<IList<string>>(new List<string> { PublicWidgetZones.HomepageBottom });
    }

    public Type GetWidgetViewComponent(string widgetZone)
    {
        if (widgetZone.Equals(PublicWidgetZones.HomepageBottom, StringComparison.InvariantCultureIgnoreCase))
            return typeof(IyzicoHomepageBannerViewComponent);

        return null;
    }

    public void OverridePaymentMethodType(PaymentMethodType type)
    {
        _paymentMethodType = type;
    }

    public async Task<IList<InstallmentDto>> GetInstallmentsAsync()
    {
        var response = await _iyzicoPaymentService.GetInstallmentRatesAsync();
        var list = new List<InstallmentDto>();

        if (response?.InstallmentDetails == null)
            return list;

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

        return list;
    }
}