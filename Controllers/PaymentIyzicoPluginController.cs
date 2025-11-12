using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Payments.Iyzico.Models.Plugin;
using Nop.Plugin.Payments.Iyzico.Services;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Payments.Iyzico.Controllers;

[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
[ValidateIpAddress]
[AuthorizeAdmin]
public class PaymentIyzicoPluginController : BasePaymentController
{
    private readonly IIyzicoSettingsService _iyzicoSettingsService;
    private readonly IIyzicoLocalizationService _iyzicoLocalizationService;
    private readonly INotificationService _notificationService;
    private readonly IPermissionService _permissionService;

    public PaymentIyzicoPluginController(
        IIyzicoSettingsService iyzicoSettingsService,
        IIyzicoLocalizationService iyzicoLocalizationService,
        INotificationService notificationService,
        IPermissionService permissionService)
    {
        _iyzicoSettingsService = iyzicoSettingsService;
        _iyzicoLocalizationService = iyzicoLocalizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS))
            return AccessDeniedView();

        var model = await _iyzicoSettingsService.GetConfigModelAsync(); 
        return View(IyzicoDefaults.ConfigureViewPath, model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(IyzicoPluginConfigurationModel model)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS))
            return AccessDeniedView();

        if (!ModelState.IsValid)
            return await Configure(); 

        await _iyzicoSettingsService.SaveConfigModelAsync(model);
        _notificationService.SuccessNotification("Iyzico ayarları kaydedildi.");

        return RedirectToAction("Configure"); 
    }

    [HttpPost]
    public async Task<IActionResult> UpdateLocalization()
    {
        await _iyzicoLocalizationService.IyzicoUpdateLocalizationAsync();

        _notificationService.SuccessNotification("Iyzico lokalizasyon güncellendi.");

        return RedirectToAction("Configure");
    }
}
