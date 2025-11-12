using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Nop.Plugin.Payments.Iyzico.Models.Base;
public class IyzicoItemTransaction
{
    [JsonPropertyName("itemId")]
    public string ItemId { get; set; }

    [JsonPropertyName("paymentTransactionId")]
    public string PaymentTransactionId { get; set; }

    [JsonPropertyName("transactionStatus")]
    public int TransactionStatus { get; set; }

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("paidPrice")]
    public decimal PaidPrice { get; set; }

    [JsonPropertyName("merchantCommissionRate")]
    public decimal MerchantCommissionRate { get; set; }

    [JsonPropertyName("merchantCommissionRateAmount")]
    public decimal MerchantCommissionRateAmount { get; set; }

    [JsonPropertyName("iyziCommissionRateAmount")]
    public decimal IyziCommissionRateAmount { get; set; }

    [JsonPropertyName("iyziCommissionFee")]
    public decimal IyziCommissionFee { get; set; }

    [JsonPropertyName("blockageRate")]
    public decimal BlockageRate { get; set; }

    [JsonPropertyName("blockageRateAmountMerchant")]
    public decimal BlockageRateAmountMerchant { get; set; }

    [JsonPropertyName("blockageRateAmountSubMerchant")]
    public decimal BlockageRateAmountSubMerchant { get; set; }

    [JsonPropertyName("blockageResolvedDate")]
    public string BlockageResolvedDate { get; set; }

    [JsonPropertyName("subMerchantPrice")]
    public decimal SubMerchantPrice { get; set; }

    [JsonPropertyName("subMerchantPayoutRate")]
    public decimal SubMerchantPayoutRate { get; set; }

    [JsonPropertyName("subMerchantPayoutAmount")]
    public decimal SubMerchantPayoutAmount { get; set; }

    [JsonPropertyName("merchantPayoutAmount")]
    public decimal MerchantPayoutAmount { get; set; }

    [JsonPropertyName("convertedPayout")]
    public IyzicoConvertedPayout ConvertedPayout { get; set; }
}