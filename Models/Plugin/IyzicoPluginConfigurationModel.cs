using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Payments.Iyzico.Models.Plugin
{
    public record IyzicoPluginConfigurationModel : BaseNopModel, ISettingsModel
    {
        public int ActiveStoreScopeConfiguration { get; set; }

        [NopResourceDisplayName("Plugins.Payments.Iyzico.ApiKey")]
        public string ApiKey { get; set; }
        public bool ApiKey_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Payments.Iyzico.SecurityKey")]
        public string SecurityKey { get; set; }
        public bool SecurityKey_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Payments.Iyzico.ShowHomepageBanner")]
        public bool ShowHomepageBanner { get; set; }
        public bool ShowHomepageBanner_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Payments.Iyzico.NoInstallment")]
        public bool NoInstallment { get; set; }
        public bool NoInstallment_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Payments.Iyzico.TestMode")]
        public bool TestMode { get; set; }
        public bool TestMode_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Payments.Iyzico.Non3D")]
        public bool Non3D { get; set; }
        public bool Non3D_OverrideForStore { get; set; }
    }
}
