//using Microsoft.AspNetCore.Mvc;
//using Nop.Plugin.Payments.Iyzico.Services;
//using Nop.Services.Messages;
//using Nop.Web.Framework;
//using Nop.Web.Framework.Controllers;

//namespace Nop.Plugin.Payments.Iyzico.Controllers
//{
//    [Area(AreaNames.ADMIN)]
//    public class PaymentIyzicoTestController : BasePaymentController
//    {
//        private readonly IIyzicoPaymentService _iyzicoService;
//        private readonly INotificationService _notificationService;

//        public PaymentIyzicoTestController(IIyzicoPaymentService iyzicoService,
//                                           INotificationService notificationService)
//        {
//            _iyzicoService = iyzicoService;
//            _notificationService = notificationService;
//        }

//        [HttpPost]
//        public async Task<IActionResult> GetBin([FromForm] string binNumber)
//        {
//            try
//            {
//                var result = await _iyzicoService.GetBinDetailAsync(binNumber);
//                _notificationService.SuccessNotification("Bin sorgulama başarılı.");
//                return Json(result);
//            }
//            catch (Exception ex)
//            {
//                _notificationService.ErrorNotification($"Bin sorgulama hatası: {ex.Message}");
//                return Json(new { error = ex.Message });
//            }
//        }

//        [HttpPost]
//        public async Task<IActionResult> GetInstallment([FromForm] string binNumber, [FromForm] decimal price)
//        {
//            try
//            {
//                var result = await _iyzicoService.GetInstallmentRatesAsync(binNumber, price);
//                _notificationService.SuccessNotification("Taksit sorgulama başarılı.");
//                return Json(result);
//            }
//            catch (Exception ex)
//            {
//                _notificationService.ErrorNotification($"Taksit sorgulama hatası: {ex.Message}");
//                return Json(new { error = ex.Message });
//            }
//        }
//    }
//}
