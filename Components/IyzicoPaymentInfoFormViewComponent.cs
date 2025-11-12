using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.UI;

namespace Nop.Plugin.Payments.Iyzico.Components;

[ViewComponent(Name = "IyzicoPaymentInfoForm")]
public class IyzicoPaymentInfoFormViewComponent : NopViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(IyzicoPaymentInfoModel model)
    {
        return View("~/Plugins/Payments.Iyzico/Views/Shared/Components/IyzicoPaymentInfoForm/Default.cshtml", model);
    }
}
