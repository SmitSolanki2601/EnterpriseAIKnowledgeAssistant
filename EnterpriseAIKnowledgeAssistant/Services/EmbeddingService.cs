using EnterpriseAIKnowledgeAssistant.Models;
using System.Text;
using System.Text.Json;

namespace EnterpriseAIKnowledgeAssistant.Services
{
    public class EmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public EmbeddingService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<List<float>> GenerateEmbeddingAsync(
        string text)
        {
            var apiKey = _configuration["AI:ApiKey"];

            var request = new
            {
                model = "models/gemini-embedding-001",

                content = new
                {
                    parts = new[]
                    {
                    new
                    {
                        text = text
                    }
                }
                },
                output_dimensionality = 768
            };

            var json = JsonSerializer.Serialize(request);

            using var req = new HttpRequestMessage(
                HttpMethod.Post,
                "v1beta/models/gemini-embedding-001:embedContent");

            req.Headers.Add(
                "x-goog-api-key",
                apiKey);

            req.Content = new StringContent(

                json,
                Encoding.UTF8,
                "application/json");

            var response =
                await _httpClient.SendAsync(req);

            var responseJson =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Embedding API Error: {response.StatusCode} - {responseJson}");
            }

            var embeddingResponse =
                JsonSerializer.Deserialize<GeminiEmbeddingResponse>(
                    responseJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return embeddingResponse?
                .Embedding?
                .Values ??
                new List<float>();
        }
    }
}
