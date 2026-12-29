using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AfterApp;
using AfterApp.Interfaces;
using System.Threading.Tasks;

namespace AfterApp.Adapters
{
    public class OpenAiCompatibleAdapter : IAiService
    {
        private static readonly HttpClient HttpClient = new();

        private readonly string _apiKey;
        private readonly string _model;
        private readonly Uri _baseAddress;

        public OpenAiCompatibleAdapter(
            string apiKey,
            string model = "openai/gpt-oss-120b",
            string baseUrl = "https://api.groq.com/openai/v1/")
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("API key is required.", nameof(apiKey));

            _apiKey = apiKey;
            _model = model;
            _baseAddress = new Uri(baseUrl);
        }

        public AiResponse Process(AiRequest request)
        {
            try
            {
                var payload = new
                {
                    model = _model,
                    messages = new[]
                    {
                        new { role = "user", content = request.Prompt }
                    }
                };

                using var message = new HttpRequestMessage(
                    HttpMethod.Post,
                    new Uri(_baseAddress, "chat/completions"));

                message.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", _apiKey);
                message.Content = JsonContent.Create(payload);

                using var response = HttpClient
                    .SendAsync(message)
                    .GetAwaiter()
                    .GetResult();

                string json = response.Content
                    .ReadAsStringAsync()
                    .GetAwaiter()
                    .GetResult();

                if (!response.IsSuccessStatusCode)
                {
                    string errorMessage = TryReadErrorMessage(json);
                    return new AiResponse
                    {
                        Output = $"Online AI error {(int)response.StatusCode}: {errorMessage}",
                        Success = false
                    };
                }

                using var doc = JsonDocument.Parse(json);
                string? content = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                return new AiResponse
                {
                    Output = content ?? string.Empty,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                return new AiResponse
                {
                    Output = $"Online AI exception: {ex.Message}",
                    Success = false
                };
            }
        }

        private static string TryReadErrorMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("error", out var error) &&
                    error.TryGetProperty("message", out var message))
                {
                    return message.GetString() ?? json;
                }
            }
            catch
            {
                // ignore JSON parse errors
            }

            return json;
        }
    }
}