using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ProjectManagementApi.Services
{
    public class AiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public AiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _config["OpenRouter:ApiKey"]);

            _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost");
        }

        public async Task<string> AskAI(string prompt)
        {
            var requestBody = new
            {
                model = _config["OpenRouter:Model"],
                messages = new[]
                {
                new { role = "user", content = prompt }
            }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                "https://openrouter.ai/api/v1/chat/completions",
                content
            );

            var responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine(responseString);
            var json = JsonDocument.Parse(responseString);

            if (json.RootElement.TryGetProperty("error", out var error))
            {
                var errorMessage = error.GetProperty("message").GetString();
                throw new Exception($"OpenRouter error: {errorMessage}");
            }

            // ✅ Safe parsing
            if (!json.RootElement.TryGetProperty("choices", out var choices))
            {
                throw new Exception("Invalid response: 'choices' not found");
            }

            return json
                .RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
        }
    }
}
