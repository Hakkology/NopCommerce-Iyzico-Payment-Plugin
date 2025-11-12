using Nop.Core.Configuration;

namespace Nop.Plugin.Payments.Iyzico.Models.Plugin;
public class IyzicoPluginSettings : ISettings
{
    public string ApiKey { get; set; }
    public string SecurityKey { get; set; }
    public bool TestMode { get; set; }
    public bool Non3D { get; set; }
    public bool NoInstallment { get; set; }
    public bool ShowHomepageBanner { get; set; }
}
