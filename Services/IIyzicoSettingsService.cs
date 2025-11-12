using Nop.Plugin.Payments.Iyzico.Models.Plugin;

namespace Nop.Plugin.Payments.Iyzico.Services;
public interface IIyzicoSettingsService
{
    Task<IyzicoPluginSettings> GetSettingsAsync(int storeScope = 0);
    Task<IyzicoPluginConfigurationModel> GetConfigModelAsync(int storeScope = 0);
    Task SaveConfigModelAsync(IyzicoPluginConfigurationModel model);
    Task InstallSettingsAsync();
    Task UninstallSettingsAsync();
}