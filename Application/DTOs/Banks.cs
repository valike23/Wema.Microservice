using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Wema.Microservice.Application.DTOs
{
    public class BankItem
    {
        [JsonPropertyName("bankName")]
        public string BankName { get; set; } = default!;

        [JsonPropertyName("bankCode")]
        public string BankCode { get; set; } = default!;

        [JsonPropertyName("bankLogo")]
        public string? BankLogo { get; set; }
    }

    public class BankEnvelope
    {
        [JsonPropertyName("result")]
        public List<BankItem> Result { get; set; } = new();
    }
}
