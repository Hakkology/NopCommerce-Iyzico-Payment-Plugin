using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Plugin.Payments.Iyzico.Services;
using Nop.Services.Catalog;
using Nop.Services.Orders;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.UI;

namespace Nop.Plugin.Payments.Iyzico.Components;

[ViewComponent(Name = "IyzicoPaymentInfo")]
public class IyzicoPaymentInfoViewComponent : NopViewComponent
{
    private readonly INopHtmlHelper _nopHtmlHelper;
    private readonly IIyzicoSettingsService _iyzicoSettingsService;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IProductService _productService;
    private readonly IWorkContext _workContext;
    private readonly IOrderTotalCalculationService _orderTotalCalculationService;
    private readonly IStoreContext _storeContext;
    private readonly IIyzicoPaymentService _iyzicoPaymentService;

    public IyzicoPaymentInfoViewComponent(
        INopHtmlHelper nopHtmlHelper,
        IIyzicoSettingsService iyzicoSettingsService,
        IWorkContext workContext,
        IStoreContext storeContext,
        IProductService productService,
        IOrderTotalCalculationService orderTotalCalculationService,
        IIyzicoPaymentService iyzicoPaymentService,
        IShoppingCartService shoppingCartService)
    {
        _nopHtmlHelper = nopHtmlHelper;
        _iyzicoSettingsService = iyzicoSettingsService;
        _workContext = workContext;
        _storeContext = storeContext;
        _productService = productService;
        _orderTotalCalculationService = orderTotalCalculationService;
        _iyzicoPaymentService = iyzicoPaymentService;
        _shoppingCartService = shoppingCartService;
    }
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        var settings = await _iyzicoSettingsService.GetSettingsAsync();
        var model = new IyzicoPaymentInfoModel();
        model.InstallmentEnabled = !settings.NoInstallment;

        var customer = await _workContext.GetCurrentCustomerAsync();
        var cart = await _shoppingCartService.GetShoppingCartAsync(customer, Nop.Core.Domain.Orders.ShoppingCartType.ShoppingCart, await _storeContext.GetActiveStoreScopeConfigurationAsync());
        var (shoppingCartTotal, _, _, _, _, _) = await _orderTotalCalculationService.GetShoppingCartTotalAsync(cart);
        model.ShoppingCartTotal = shoppingCartTotal ?? 0;

        if (model.InstallmentEnabled)
        {
            model.InstallmentChoices.Add(new SelectListItem
            {
                Text = "1 Taksit",
                Value = "1",
                Selected = true
            });
        }

        // ExpireYears
        for (var i = 0; i < 15; i++)
        {
            var year = (DateTime.Now.Year + i).ToString();
            model.ExpireYears.Add(new SelectListItem { Text = year, Value = year });
        }

        // ExpireMonths
        for (var i = 1; i <= 12; i++)
        {
            model.ExpireMonths.Add(new SelectListItem
            {
                Text = i.ToString("D2"),
                Value = i.ToString("D2")
            });
        }

        return View("~/Plugins/Payments.Iyzico/Views/PaymentInfo.cshtml", model);
    }
}
