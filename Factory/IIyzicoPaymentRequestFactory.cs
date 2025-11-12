using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Plugin.Payments.Iyzico.Models.Request;
using Nop.Services.Payments;

namespace Nop.Plugin.Payments.Iyzico.Factory;
public interface IIyzicoPaymentRequestFactory
{
    Task<IyzicoNon3DPaymentRequest> PrepareNon3DPaymentRequestAsync(ProcessPaymentRequest processPaymentRequest, IyzicoPaymentCardInfo paymentCard);
    Task<IyzicoSecure3DPaymentRequest> PrepareSecure3DPaymentRequestAsync(ProcessPaymentRequest processPaymentRequest, IyzicoPaymentCardInfo paymentCard);
}
