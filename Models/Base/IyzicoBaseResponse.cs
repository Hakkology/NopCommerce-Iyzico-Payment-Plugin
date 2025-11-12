using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Nop.Plugin.Payments.Iyzico.Models.Base;
public class IyzicoBaseResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } 

    [JsonPropertyName("locale")]
    public string Locale { get; set; }

    [JsonPropertyName("systemTime")]
    public long SystemTime { get; set; }

    [JsonPropertyName("conversationId")]
    public string ConversationId { get; set; }

    [JsonPropertyName("errorCode")]
    public string ErrorCode { get; set; }

    [JsonPropertyName("errorMessage")]
    public string ErrorMessage { get; set; }
}
