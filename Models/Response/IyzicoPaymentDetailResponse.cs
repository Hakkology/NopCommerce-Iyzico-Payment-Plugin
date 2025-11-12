using System.Collections.Generic;
using System.Text.Json.Serialization;
using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Response
{
    public class IyzicoPaymentDetailResponse : IyzicoBaseResponse
    {
        [JsonPropertyName("paymentId")]
        public string PaymentId { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("paidPrice")]
        public decimal PaidPrice { get; set; }

        [JsonPropertyName("installment")]
        public int Installment { get; set; }

        [JsonPropertyName("fraudStatus")]
        public int FraudStatus { get; set; }

        [JsonPropertyName("merchantCommissionRate")]
        public decimal MerchantCommissionRate { get; set; }

        [JsonPropertyName("merchantCommissionRateAmount")]
        public decimal MerchantCommissionRateAmount { get; set; }

        [JsonPropertyName("iyziCommissionRateAmount")]
        public decimal IyziCommissionRateAmount { get; set; }

        [JsonPropertyName("iyziCommissionFee")]
        public decimal IyziCommissionFee { get; set; }

        [JsonPropertyName("cardType")]
        public string CardType { get; set; }

        [JsonPropertyName("cardAssociation")]
        public string CardAssociation { get; set; }

        [JsonPropertyName("cardFamily")]
        public string CardFamily { get; set; }

        [JsonPropertyName("binNumber")]
        public string BinNumber { get; set; }

        [JsonPropertyName("lastFourDigits")]
        public string LastFourDigits { get; set; }

        [JsonPropertyName("basketId")]
        public string BasketId { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("itemTransactions")]
        public List<IyzicoItemTransaction> ItemTransactions { get; set; }

        [JsonPropertyName("authCode")]
        public string AuthCode { get; set; }

        [JsonPropertyName("phase")]
        public string Phase { get; set; }

        [JsonPropertyName("hostReference")]
        public string HostReference { get; set; }

        [JsonPropertyName("signature")]
        public string Signature { get; set; }

        [JsonPropertyName("paymentStatus")]
        public string PaymentStatus { get; set; }
    }
}
