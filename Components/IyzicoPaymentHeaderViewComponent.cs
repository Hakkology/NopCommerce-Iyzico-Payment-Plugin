using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.UI;

namespace Nop.Plugin.Payments.Iyzico.Components;

[ViewComponent(Name = "IyzicoPaymentHeader")]
public class IyzicoPaymentHeaderViewComponent : NopViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return View("~/Plugins/Payments.Iyzico/Views/Shared/Components/IyzicoPaymentHeader/Default.cshtml");
    }
}
