using System.Threading.Tasks;
using Nop.Services.Events;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.UI;

namespace Nop.Plugin.Payments.Iyzico.Events
{
    public class IyzicoPageEventConsumer : IConsumer<PageRenderingEvent>
    {
        private readonly INopHtmlHelper _nopHtmlHelper;

        public IyzicoPageEventConsumer(INopHtmlHelper nopHtmlHelper)
        {
            _nopHtmlHelper = nopHtmlHelper;
        }

        public Task HandleEventAsync(PageRenderingEvent eventMessage)
        {
            _nopHtmlHelper.AddCssFileParts("~/Plugins/Payments.Iyzico/Content/iyzico.css");
            return Task.CompletedTask;
        }
    }
}
