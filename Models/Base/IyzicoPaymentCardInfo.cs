using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Payments.Iyzico.Models.Base;
public class IyzicoPaymentCardInfo
{
    public string CardholderName { get; set; }
    public string CardNumber { get; set; }
    public string ExpireMonth { get; set; }
    public string ExpireYear { get; set; }
    public string CardCode { get; set; }
    public string Installment { get; set; }
}