using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.Iyzico.Models.Base;
public class IyzicoConvertedPayout
{
    [JsonPropertyName("paidPrice")]
    public decimal PaidPrice { get; set; }

    [JsonPropertyName("iyziCommissionRateAmount")]
    public decimal IyziCommissionRateAmount { get; set; }

    [JsonPropertyName("iyziCommissionFee")]
    public decimal IyziCommissionFee { get; set; }

    [JsonPropertyName("blockageRateAmountMerchant")]
    public decimal BlockageRateAmountMerchant { get; set; }

    [JsonPropertyName("blockageRateAmountSubMerchant")]
    public decimal BlockageRateAmountSubMerchant { get; set; }

    [JsonPropertyName("subMerchantPayoutAmount")]
    public decimal SubMerchantPayoutAmount { get; set; }

    [JsonPropertyName("merchantPayoutAmount")]
    public decimal MerchantPayoutAmount { get; set; }

    [JsonPropertyName("iyziConversionRate")]
    public decimal IyziConversionRate { get; set; }

    [JsonPropertyName("iyziConversionRateAmount")]
    public decimal IyziConversionRateAmount { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; }
}