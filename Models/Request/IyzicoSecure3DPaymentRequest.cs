using System.Text.Json.Serialization;
using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Request;
public class IyzicoSecure3DPaymentRequest : IyzicoBaseRequest
{
    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("paidPrice")]
    public decimal PaidPrice { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "TRY";

    [JsonPropertyName("installment")]
    public int Installment { get; set; } = 1;

    [JsonPropertyName("paymentChannel")]
    public string PaymentChannel { get; set; } = "WEB";

    [JsonPropertyName("basketId")]
    public string BasketId { get; set; }

    [JsonPropertyName("paymentGroup")]
    public string PaymentGroup { get; set; } = "PRODUCT";

    [JsonPropertyName("callbackUrl")]
    public string CallbackUrl { get; set; }

    [JsonPropertyName("paymentCard")]
    public IyzicoPaymentCard PaymentCard { get; set; }

    [JsonPropertyName("buyer")]
    public IyzicoBuyer Buyer { get; set; }

    [JsonPropertyName("shippingAddress")]
    public IyzicoAddress ShippingAddress { get; set; }

    [JsonPropertyName("billingAddress")]
    public IyzicoAddress BillingAddress { get; set; }

    [JsonPropertyName("basketItems")]
    public List<IyzicoBasketItem> BasketItems { get; set; }
}

