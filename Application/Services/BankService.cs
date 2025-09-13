using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Wema.Microservice.Application.Abstractions;
using Wema.Microservice.Application.DTOs;

namespace Wema.Microservice.Application.Services
{
    public class BankService : IBankService
    {
        private readonly HttpClient _http;
        private readonly string _base;
        private readonly string _path;
        private readonly string _subKey;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public BankService(HttpClient http, IConfiguration cfg)
        {
            _http = http;
            _base = cfg["AlatApi:BaseUrl"]!;
            _path = cfg["AlatApi:GetBanksPath"]!;
            _subKey = cfg["AlatApi:SubscriptionKey"]!;
        }

        // Return normalized envelope { result: [...] }
        public async Task<string> GetBanksRawJsonAsync()
        {
            var req = new HttpRequestMessage(HttpMethod.Get, $"{_base.TrimEnd('/')}{_path}");
            req.Headers.Add("Ocp-Apim-Subscription-Key", _subKey);

            var res = await _http.SendAsync(req);
            res.EnsureSuccessStatusCode();
            var raw = await res.Content.ReadAsStringAsync();

            // Try to parse either:
            // 1) Already-wrapped: { result: [...] }
            // 2) Bare array: [ { bankName, bankCode, bankLogo }, ... ]
            // 3) Other vendor shapes with similar property names
            List<BankItem>? items = null;

            try
            {
                // Case 1: Already the target envelope
                var env = JsonSerializer.Deserialize<BankEnvelope>(raw, JsonOpts);
                if (env?.Result is { Count: > 0 })
                {
                    items = env.Result;
                }
            }
            catch { /* fallthrough */ }

            if (items is null)
            {
                try
                {
                    // Case 2: Bare array
                    var arr = JsonSerializer.Deserialize<List<BankItem>>(raw, JsonOpts);
                    if (arr is { Count: > 0 }) items = arr;
                }
                catch { /* fallthrough */ }
            }

            // If still null, last attempt: try to locate a property named "data" or "banks"
            if (items is null)
            {
                using var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var propName in new[] { "data", "banks", "result" })
                    {
                        if (doc.RootElement.TryGetProperty(propName, out var el) && el.ValueKind == JsonValueKind.Array)
                        {
                            items = JsonSerializer.Deserialize<List<BankItem>>(el.GetRawText(), JsonOpts);
                            break;
                        }
                    }
                }
            }

            items ??= new(); // never return null

            // Optional tiny adjustment: de-duplicate by bankCode, keep first
            items = items
                .GroupBy(b => (b.BankCode ?? "").Trim())
                .Select(g => g.First())
                .OrderBy(b => b.BankName)
                .ToList();

            // Re-wrap to exact target shape
            var normalized = new BankEnvelope { Result = items };
            return JsonSerializer.Serialize(normalized);
        }
    }
}
