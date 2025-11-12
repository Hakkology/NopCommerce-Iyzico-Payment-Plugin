using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Payments.Iyzico.Models.Base;
using Nop.Plugin.Payments.Iyzico.Models.Response;
using Nop.Services.Payments;

namespace Nop.Plugin.Payments.Iyzico.Services;
public interface IIyzicoPaymentService
{
    Task CompletePaymentProcessAsync(Order order, string merchantOid, string status, string failReason = null, string totalAmount = null, string refundAmount = null, bool? isPartialRefund = null);
    Task<IyzicoPaymentBinResponse> GetBinDetailAsync(string binNumber);
    Task<IyzicoPaymentInstallmentResponse> GetInstallmentRatesAsync(string? binNumber = null);
    Task<IyzicoPaymentDetailResponse> GetPaymentDetailsAsync(string paymentId);
    Task<IyzicoBasePaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest processPaymentRequest, IyzicoPaymentCardInfo paymentCard);
    Task<IyzicoPaymentDetailResponse> ConfirmPaymentSecure3DAsync(string paymentId, string conversationId, string conversationData);
    Task<IyzicoPaymentRefundResponse> ProcessPaymentRefundAsync(string paymentId, decimal amount);
    Task<IyzicoPaymentCancelResponse> ProcessPaymentCancelAsync(string paymentId);
}
