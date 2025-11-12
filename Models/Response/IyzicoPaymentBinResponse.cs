using System.Text.Json.Serialization;
using Nop.Plugin.Payments.Iyzico.Models.Base;

namespace Nop.Plugin.Payments.Iyzico.Models.Response;
public class IyzicoPaymentBinResponse : IyzicoBaseResponse
{
    [JsonPropertyName("binNumber")]
    public string BinNumber { get; set; }

    [JsonPropertyName("cardType")]
    public string CardType { get; set; }

    [JsonPropertyName("cardAssociation")]
    public string CardAssociation { get; set; }

    [JsonPropertyName("cardFamily")]
    public string CardFamily { get; set; }

    [JsonPropertyName("bankName")]
    public string BankName { get; set; }

    [JsonPropertyName("bankCode")]
    public int BankCode { get; set; }

    [JsonPropertyName("commercial")]
    public int Commercial { get; set; }
}