using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.Iyzico.Models.Base;
public class IyzicoBaseRequest
{
    [JsonPropertyName("conversationId")]
    public string ConversationId { get; set; }

    [JsonPropertyName("locale")]
    public string Locale { get; set; } = "tr";
}