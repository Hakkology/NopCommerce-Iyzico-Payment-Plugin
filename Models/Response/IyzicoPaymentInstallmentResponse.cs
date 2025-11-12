using System.Text.Json.Serialization;
using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Response;
public class IyzicoPaymentInstallmentResponse : IyzicoBaseResponse
{
    [JsonPropertyName("installmentDetails")]
    public List<IyzicoPaymentInstallmentDetails> InstallmentDetails { get; set; }
}

public class IyzicoPaymentInstallmentDetails
{
    [JsonPropertyName("binNumber")]
    public string BinNumber { get; set; }

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("cardType")]
    public string CardType { get; set; }

    [JsonPropertyName("cardAssociation")]
    public string CardAssociation { get; set; }

    [JsonPropertyName("cardFamilyName")]
    public string CardFamilyName { get; set; }

    [JsonPropertyName("force3ds")]
    public int Force3ds { get; set; }

    [JsonPropertyName("bankCode")]
    public int BankCode { get; set; }

    [JsonPropertyName("bankName")]
    public string BankName { get; set; }

    [JsonPropertyName("forceCvc")]
    public int ForceCvc { get; set; }

    [JsonPropertyName("commercial")]
    public int Commercial { get; set; }

    [JsonPropertyName("dccEnabled")]
    public int DccEnabled { get; set; }

    [JsonPropertyName("agricultureEnabled")]
    public int AgricultureEnabled { get; set; }

    [JsonPropertyName("installmentPrices")]
    public List<IyzicoPaymentInstallmentPrice> InstallmentPrices { get; set; }
}

public class IyzicoPaymentInstallmentPrice
{
    [JsonPropertyName("installmentNumber")]
    public int InstallmentNumber { get; set; }

    [JsonPropertyName("totalPrice")]
    public decimal TotalPrice { get; set; }

    [JsonPropertyName("installmentPrice")]
    public decimal InstallmentPrice { get; set; }
}