using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Response;
public class IyzicoBasePaymentResponse : IyzicoBaseResponse
{
    [JsonPropertyName("paymentId")]
    public string PaymentId { get; set; }

    [JsonPropertyName("paidPrice")]
    public decimal? PaidPrice { get; set; }

    // Sadece 3DS için döner
    [JsonPropertyName("threeDSHtmlContent")]
    public string ThreeDSHtmlContent { get; set; }
}
