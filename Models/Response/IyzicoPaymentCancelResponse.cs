using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Response;
public class IyzicoPaymentCancelResponse : IyzicoBaseResponse
{
    public string PaymentId { get; set; }
    public string AuthCode { get; set; }
    public string HostReference { get; set; }
    public bool Retryable { get; set; }
    public string Signature { get; set; }
}
