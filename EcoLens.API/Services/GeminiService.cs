using System.Text;
using System.Text.Json;
using EcoLens.API.Models;

namespace EcoLens.API.Services
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        private static readonly string[] _models = new[]
        {
            "google/gemma-3-27b-it:free",
            "google/gemma-3-12b-it:free",
            "google/gemma-4-31b-it:free",
            "nvidia/nemotron-nano-12b-v2-vl:free",
            "google/gemma-3-4b-it:free"
        };

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(45);
            _apiKey = configuration["OpenRouter:ApiKey"]
                ?? throw new InvalidOperationException("OpenRouter API key missing.");
        }

        public async Task<AnalysisResult> AnalyzeImageAsync(string base64Image, string mimeType)
        {
            var prompt = @"You are an environmental impact expert with deep knowledge of Haitian cuisine and local food culture.

IMPORTANT - Haitian dish recognition guide (use this to correctly identify dishes):
- Yellow/golden thick porridge with vegetables (spinach, carrots, peppers) = ""Maïs moulu ak legim"" (ground corn with vegetables)
- Yellow porridge with fish or herring = ""Maïs moulu ak hareng"" (ground corn with herring)
- Black rice with black mushrooms = ""Diri djon djon"" (black mushroom rice)
- Red/pink rice with kidney beans = ""Diri kole ak pwa"" (rice and beans)
- Fried plantain slices (green, smashed flat) = ""Bannann peze"" (twice-fried plantain / tostones)
- Fried ripe plantain (yellow-brown, soft) = ""Bannann fri"" (fried sweet plantain)
- Braised goat meat in brown sauce = ""Kabrit nan sos"" (braised goat)
- Fried pork pieces (crispy, golden) = ""Griot"" (Haitian fried pork)
- Chicken stewed in brown/dark sauce = ""Poulet nan sos"" (Haitian stewed chicken)
- Fish in tomato-based sauce = ""Pwason nan sos"" (fish in sauce)
- Mashed root vegetables (malanga, plantain, yam) = ""Tonmtonm"" (mashed breadfruit/roots)
- Stewed black beans (thick black soup) = ""Soup pwa nwa"" (black bean soup)
- Layered sandwich with fried meat = ""Pain patate"" or Haitian sandwich
- Thick pumpkin/squash orange soup = ""Soup joumou"" (pumpkin soup)
- Sweet potato pudding (dark brown, dense) = ""Pain patate"" (sweet potato pudding)

If the image does NOT match any Haitian dish, identify it normally by its real name.

Rules for carbonScore (0-100):
- 0-20 = Very low impact (fresh local vegetables, fruits, water, plant-based local dishes)
- 21-40 = Low impact (grains, legumes, local cooked dishes, eggs)
- 41-60 = Medium impact (dairy, packaged goods, poultry, electronics accessories)
- 61-80 = High impact (red meat, appliances, fast fashion, imported goods)
- 81-100 = Very high impact (beef, large electronics, single-use plastics)

Rules for co2Estimate: provide a realistic CO2 estimate based on the actual object identified.
Rules for impactEmoji: choose the most fitting emoji (🌿🌱🍃♻️⚡🌍💚).

Respond ONLY with this exact JSON, no other text, no markdown:
{
  ""objectName"": ""Exact name of the detected object or dish"",
  ""carbonScore"": 15,
  ""impactLevel"": ""Low"",
  ""co2Estimate"": ""~0.4 kg CO2 equivalent"",
  ""impactEmoji"": ""🌿"",
  ""ecoAlternative"": ""A realistic eco-friendly alternative or improvement"",
  ""localContext"": ""A practical suggestion specific to Haiti and local markets"",
  ""tips"": [""Specific tip 1"", ""Specific tip 2"", ""Specific tip 3""]
}";

            Exception? lastException = null;

            foreach (var model in _models)
            {
                try
                {
                    var result = await TryAnalyzeWithModelAsync(base64Image, mimeType, prompt, model);
                    if (result != null) return result;
                }
                catch (Exception ex) when (ex.Message.Contains("429") || ex.Message.Contains("TooManyRequests") || ex.Message.Contains("rate"))
                {
                    lastException = ex;
                    continue;
                }
            }

            throw new Exception($"All models are currently rate-limited. Please retry in a moment. Last error: {lastException?.Message}");
        }

        private async Task<AnalysisResult?> TryAnalyzeWithModelAsync(string base64Image, string mimeType, string prompt, string model)
        {
            var requestBody = new
            {
                model,
                max_tokens = 1024,
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = new object[]
                        {
                            new
                            {
                                type = "image_url",
                                image_url = new
                                {
                                    url = $"data:{mimeType};base64,{base64Image}"
                                }
                            },
                            new { type = "text", text = prompt }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost:5173");
            _httpClient.DefaultRequestHeaders.Add("X-Title", "EcoLens");

            var response = await _httpClient.PostAsync(
                "https://openrouter.ai/api/v1/chat/completions", content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                throw new Exception($"429 TooManyRequests: {responseString}");

            if (!response.IsSuccessStatusCode)
                throw new Exception($"OpenRouter error ({response.StatusCode}): {responseString}");

            using var doc = JsonDocument.Parse(responseString);
            var rawText = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "{}";

            rawText = rawText.Replace("```json", "").Replace("```", "").Trim();

            var jsonStart = rawText.IndexOf('{');
            var jsonEnd = rawText.LastIndexOf('}');
            if (jsonStart >= 0 && jsonEnd >= 0 && jsonEnd > jsonStart)
                rawText = rawText.Substring(jsonStart, jsonEnd - jsonStart + 1);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<AnalysisResult>(rawText, options);

            return result ?? new AnalysisResult
            {
                ObjectName = "Unidentified object",
                CarbonScore = 50,
                ImpactLevel = "Medium",
                ImpactEmoji = "🌱",
                Co2Estimate = "Estimate not available",
                EcoAlternative = "Prioritize locally sourced products.",
                LocalContext = "Check local markets in your area.",
                Tips = new List<string> { "Reduce", "Reuse", "Recycle" }
            };
        }
    }
}