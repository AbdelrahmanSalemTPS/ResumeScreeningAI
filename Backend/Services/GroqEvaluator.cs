using ResumeScreeningAI.Backend.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ResumeScreeningAI.Services
{
    public class GroqEvaluator
    {
        private readonly ILogger<GroqEvaluator> _logger;
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public GroqEvaluator(IConfiguration config, ILogger<GroqEvaluator> logger)
        {
            _logger = logger;
            _apiKey = config["Groq:ApiKey"];

            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                _logger.LogError("❌ Groq API key is missing.");
                throw new InvalidOperationException("Groq API key not found.");
            }

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.groq.com/openai/v1/")
            };

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<ResumeAnalysisResult> EvaluateAsync(string resumeText, string jobDescription, string fileName)
        {
            string prompt = $@"Here is the job description:
                                {jobDescription}

                                Here is the candidate's resume:
                                {resumeText}

                                Please evaluate the resume and return JSON in this format:
                                {{
                                  ""Score"": 0-100,
                                  ""MatchedSkills"": [""skill1"", ""skill2""],
                                  ""MissingSkills"": [""skillA"", ""skillB""],
                                  ""Summary"": ""short analysis of the candidate""
                                }}";

            var requestBody = new
            {
                model = "llama3-70b-8192",
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful resume evaluator." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.2
            };

            StringContent content = new(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync("chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("❌ Groq API failed ({StatusCode}): {Error}", response.StatusCode, errorContent);
                throw new InvalidOperationException("Groq API request failed.");
            }

            string responseBody = await response.Content.ReadAsStringAsync();

            using JsonDocument jsonDoc = JsonDocument.Parse(responseBody);

            string? rawContent = jsonDoc.RootElement.GetProperty("choices")[0]
                                                    .GetProperty("message")
                                                    .GetProperty("content")
                                                    .GetString();

            string messageContent = ExtractJsonFromResponse(rawContent ?? string.Empty);

            ResumeAnalysisResult? analysis = null;

            try
            {
                analysis = JsonSerializer.Deserialize<ResumeAnalysisResult>(messageContent ?? string.Empty,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "❌ Failed to parse Groq response for file {File}. Raw: {Raw}", fileName, messageContent);
                throw new InvalidOperationException("Failed to parse AI response.");
            }

            if (analysis == null || analysis.Score < 0 || analysis.Score > 100)
            {
                _logger.LogWarning("⚠️ Groq response parsed but failed validation for {File}. Raw: {Raw}", fileName, messageContent);
                throw new InvalidOperationException("AI result was incomplete or invalid.");
            }

            analysis.FileName = fileName;
            _logger.LogInformation("✅ Resume evaluated successfully via Groq for: {File}", fileName);
            return analysis;
        }

        private string ExtractJsonFromResponse(string content)
        {
            Match match = Regex.Match(content, @"```(?:json)?\s*(\{[\s\S]*?\})\s*```");

            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }

            Match fallbackMatch = Regex.Match(content, @"(\{[\s\S]*?\})");
            if (fallbackMatch.Success)
                return fallbackMatch.Groups[1].Value.Trim();

            throw new InvalidOperationException("No valid JSON found in response.");
        }
    }
}