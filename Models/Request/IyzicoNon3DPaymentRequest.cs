using System.Text.Json.Serialization;
using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Request
{
    public class IyzicoNon3DPaymentRequest : IyzicoBaseRequest
    {
        [JsonPropertyName("paidPrice")]
        public decimal PaidPrice { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("paymentGroup")]
        public string PaymentGroup { get; set; } = "PRODUCT";

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "TRY";

        [JsonPropertyName("basketId")]
        public string BasketId { get; set; }

        [JsonPropertyName("paymentChannel")]
        public string PaymentChannel { get; set; } = "WEB";

        [JsonPropertyName("installment")]
        public int Installment { get; set; } = 1;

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

    public class IyzicoPaymentCard
    {
        [JsonPropertyName("cardHolderName")]
        public string CardHolderName { get; set; }

        [JsonPropertyName("cardNumber")]
        public string CardNumber { get; set; }

        [JsonPropertyName("expireMonth")]
        public string ExpireMonth { get; set; }

        [JsonPropertyName("expireYear")]
        public string ExpireYear { get; set; }

        [JsonPropertyName("cvc")]
        public string Cvc { get; set; }

        [JsonPropertyName("registerCard")]
        public int RegisterCard { get; set; } = 0;
    }

    public class IyzicoBuyer
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("surname")]
        public string Surname { get; set; }

        [JsonPropertyName("identityNumber")]
        public string IdentityNumber { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("gsmNumber")]
        public string GsmNumber { get; set; }

        [JsonPropertyName("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonPropertyName("lastLoginDate")]
        public string LastLoginDate { get; set; }

        [JsonPropertyName("registrationAddress")]
        public string RegistrationAddress { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("zipCode")]
        public string ZipCode { get; set; }

        [JsonPropertyName("ip")]
        public string Ip { get; set; }
    }

    public class IyzicoAddress
    {
        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("zipCode")]
        public string ZipCode { get; set; }

        [JsonPropertyName("contactName")]
        public string ContactName { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }
    }

    public class IyzicoBasketItem
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("category1")]
        public string Category1 { get; set; }

        [JsonPropertyName("category2")]
        public string Category2 { get; set; }

        [JsonPropertyName("itemType")]
        public string ItemType { get; set; }
    }
}
