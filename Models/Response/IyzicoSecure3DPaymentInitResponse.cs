using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.Iyzico.Models.Response;
public class IyzicoSecure3DPaymentInitResponse : IyzicoBasePaymentResponse
{
    [JsonPropertyName("signature")]
    public string Signature { get; set; }
}
