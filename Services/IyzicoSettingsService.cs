using Nop.Core;
using Nop.Plugin.Payments.Iyzico.Models.Plugin;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using Nop.Services.Payments;
using Nop.Services.Plugins;

namespace Nop.Plugin.Payments.Iyzico.Services;

public class IyzicoSettingsService : IIyzicoSettingsService
{
    private readonly ISettingService _settingService;
    private readonly IStoreContext _storeContext;
    private readonly IPluginService _pluginService;
    private readonly ILogger _logger;

    public IyzicoSettingsService(ISettingService settingService, IStoreContext storeContext, IPluginService pluginService, ILogger logger)
    {
        _settingService = settingService;
        _storeContext = storeContext;
        _pluginService = pluginService;
        _logger = logger;
    }

    public async Task InstallSettingsAsync()
    {
        var settings = new IyzicoPluginSettings
        {
            ApiKey = string.Empty,
            SecurityKey = string.Empty,
            NoInstallment = false,
            TestMode = true,   
            ShowHomepageBanner = false,
            Non3D = false,
        };

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        await _settingService.SaveSettingAsync(settings, storeScope);
        await ChangePluginRedirectionSettings(settings.Non3D);
        await _logger.InformationAsync("Iyzico plugin settings installed.");
    }

    public async Task UninstallSettingsAsync()
    {
        await _settingService.DeleteSettingAsync<IyzicoPluginSettings>();
        await _logger.InformationAsync("Iyzico plugin settings uninstalled.");
    }

    public async Task<IyzicoPluginSettings> GetSettingsAsync(int storeScope = 0)
    {
        if (storeScope == 0)
        {
            var currentStore = await _storeContext.GetCurrentStoreAsync();
            if (currentStore != null && currentStore.Id > 0)
                storeScope = currentStore.Id;
            else
                storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        }

        return await _settingService.LoadSettingAsync<IyzicoPluginSettings>(storeScope);
    }

    public async Task<IyzicoPluginConfigurationModel> GetConfigModelAsync(int storeScope = 0)
    {
        if (storeScope == 0)
            storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();

        var settings = await GetSettingsAsync(storeScope);

        var model = new IyzicoPluginConfigurationModel
        {
            ActiveStoreScopeConfiguration = storeScope,
            ApiKey = settings.ApiKey,
            SecurityKey = settings.SecurityKey,
            ShowHomepageBanner = settings.ShowHomepageBanner,
            NoInstallment = settings.NoInstallment,
            TestMode = settings.TestMode,
            Non3D = settings.Non3D
        };

        model.ApiKey_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ApiKey, storeScope);
        model.SecurityKey_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.SecurityKey, storeScope);
        model.ShowHomepageBanner_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ShowHomepageBanner, storeScope);
        model.NoInstallment_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.NoInstallment, storeScope);
        model.TestMode_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.TestMode, storeScope);
        model.Non3D_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.Non3D, storeScope);

        return model;
    }

    public async Task SaveConfigModelAsync(IyzicoPluginConfigurationModel model)
    {
        var storeScope = model.ActiveStoreScopeConfiguration;
        var settings = await GetSettingsAsync(storeScope);

        settings.ApiKey = model.ApiKey;
        settings.SecurityKey = model.SecurityKey;
        settings.ShowHomepageBanner = model.ShowHomepageBanner;
        settings.TestMode = model.TestMode;
        settings.Non3D = model.Non3D;
        settings.NoInstallment = model.NoInstallment;

        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ApiKey, model.ApiKey_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.SecurityKey, model.SecurityKey_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ShowHomepageBanner, model.ShowHomepageBanner_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.TestMode, model.TestMode_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.Non3D, model.Non3D_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.NoInstallment, model.NoInstallment_OverrideForStore, storeScope, false);
        await ChangePluginRedirectionSettings(settings.Non3D);
        await _logger.InformationAsync("Iyzico plugin settings saved.");

        await _settingService.ClearCacheAsync();
    }

    private async Task ChangePluginRedirectionSettings(bool non3D)
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var newType = non3D
            ? PaymentMethodType.Standard    // Non3D => Standard
            : PaymentMethodType.Redirection; // 3D => Redirection

        var iyzicoPlugin = await _pluginService.GetPluginDescriptorBySystemNameAsync<IyzicoPaymentProcessor>(
            "Payments.Iyzico",
            loadMode: LoadPluginsMode.InstalledOnly,
            storeId: storeScope);

        if (iyzicoPlugin == null)
            return;

        var plugin = iyzicoPlugin.Instance<IyzicoPaymentProcessor>();
        if (plugin == null)
            return;

        plugin.OverridePaymentMethodType(newType);
        
    }
}
