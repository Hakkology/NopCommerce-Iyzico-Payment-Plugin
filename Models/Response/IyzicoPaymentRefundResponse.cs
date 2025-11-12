using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Response;
public class IyzicoPaymentRefundResponse : IyzicoBaseResponse
{
    public string PaymentId { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; }
    public string AuthCode { get; set; }
    public string RefundHostReference { get; set; }
    public bool Retryable { get; set; }
    public string Signature { get; set; }
}
