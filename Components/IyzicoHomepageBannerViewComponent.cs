using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Payments.Iyzico.Services;
using Nop.Services.Logging;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Payments.Iyzico.Components
{
    [ViewComponent(Name = "IyzicoHomepageBanner")]
    public class IyzicoHomepageBannerViewComponent : NopViewComponent
    {
        private readonly IIyzicoSettingsService _iyzicoSettingsService;
        private readonly ILogger _logger;

        public IyzicoHomepageBannerViewComponent(IIyzicoSettingsService iyzicoSettingsService, ILogger logger)
        {
            _iyzicoSettingsService = iyzicoSettingsService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
        {
            try
            {
                var settings = await _iyzicoSettingsService.GetSettingsAsync();
                //await _logger.InformationAsync($"Iyzico Banner: Settings loaded. ShowHomepageBanner={settings.ShowHomepageBanner}");

                if (!settings.ShowHomepageBanner)
                {
                    //await _logger.InformationAsync("Iyzico Banner: ShowHomepageBanner is false. Returning empty content.");
                    return Content(string.Empty);
                }

                //await _logger.InformationAsync("Iyzico Banner: Rendering banner view.");
                return View("~/Plugins/Payments.Iyzico/Views/Shared/Components/IyzicoHomepageBanner/Default.cshtml");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("Iyzico Banner: Error while rendering banner.", ex);
                return Content(string.Empty);
            }
        }
    }
}
