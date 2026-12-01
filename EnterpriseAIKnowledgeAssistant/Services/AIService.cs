using EnterpriseAIKnowledgeAssistant.Models;
using System.Net;
using System.Text;
using System.Text.Json;

namespace EnterpriseAIKnowledgeAssistant.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public AIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task<string> AskAsync(string question)
        {
            var apiKey = _configuration["AI:ApiKey"];
            var systemPrompt = _configuration["AI:SystemPrompt"];
            //var model = _configuration["AI:Model"];

            var request = new
            {
                systemInstruction = new
                {
                    parts = new[]
                                {
                                    new
                                    {
                                        text = systemPrompt
                                    }
                                }
                },

                contents = new[]
                                 {
                                    new
                                    {
                                        parts = new[]
                                        {
                                            new
                                            {
                                                text = question
                                            }
                                        }
                                    }
                                }
            };

            var json = JsonSerializer.Serialize(request);

            using var req = new HttpRequestMessage(
                                HttpMethod.Post,
                                "v1beta/models/gemini-3.6-flash:generateContent"
                                );

            req.Headers.Add("x-goog-api-key", apiKey);

            req.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(req);

            var responseJson =
                await response.Content.ReadAsStringAsync();

            //Console.WriteLine($"Status: {response.StatusCode}");
            //Console.WriteLine($"Response: {responseJson}");
            //deserialize the response and return only the AI's answer.
            if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
            {
                return "Gemini is currently busy. Please try again in a few seconds.";
            }

            if (!response.IsSuccessStatusCode)
            {
                return $"Gemini API error: {response.StatusCode}";
            }
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var geminiResponse =
                JsonSerializer.Deserialize<GeminiResponse>(
                    responseJson,
                    options);

            Console.WriteLine($"Candidates: {geminiResponse?.Candidates?.Count}");

            Console.WriteLine("Gemini Response:", geminiResponse);

            var answer = geminiResponse?
                             .Candidates
                             .FirstOrDefault()?
                             .Content
                             .Parts
                             .FirstOrDefault()?
                             .Text;

            Console.WriteLine($"Answer: {answer}");

            return answer ?? "No response received.";
        }

        public async Task<string> AskWithContextAsync(
    string question,
    string context)
        {
            var apiKey = _configuration["AI:ApiKey"];

            var systemPrompt = """
        You are an enterprise knowledge assistant.

        Answer the user's question using only the information
        provided in the Context section.

        Do not use your general knowledge to invent information.

        If the answer cannot be found in the provided context,
        respond with:
        "The requested information was not found in the available documents."

        Keep the answer clear and concise.
        """;

            var userPrompt = $"""
        Context:
        --------------------
        {context}
        --------------------

        Question:
        {question}
        """;

            var request = new
            {
                systemInstruction = new
                {
                    parts = new[]
                    {
                new
                {
                    text = systemPrompt
                }
            }
                },

                contents = new[]
                {
            new
            {
                role = "user",

                parts = new[]
                {
                    new
                    {
                        text = userPrompt
                    }
                }
            }
        }
            };

            var json =
                JsonSerializer.Serialize(request);

            using var req = new HttpRequestMessage(
                HttpMethod.Post,
                "v1beta/models/gemini-3.6-flash:generateContent");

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
                    $"Gemini API error: {response.StatusCode} - {responseJson}");
            }

            var options =
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

            var geminiResponse =
                JsonSerializer.Deserialize<GeminiResponse>(
                    responseJson,
                    options);

            var answer = geminiResponse?
                .Candidates
                .FirstOrDefault()?
                .Content
                .Parts
                .FirstOrDefault()?
                .Text;

            return answer ?? "No response received.";
        }
    }
}
