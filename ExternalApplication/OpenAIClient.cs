using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StoryManagerForSkyrim
{
    public static class OpenAIClient
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public static async Task<string> GenerateCharacterJsonAsync()
        {
            string apiKey = Secrets.GetOpenAIApiKey();
            string prompt = Prompts.GenerateFullNpcMysteryJson;

            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {
                    new { role = "system", content = "You are a tool for generating character data for Skyrim mods. Return only raw JSON with no explanation, formatting, or markdown syntax like ```json." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.6
            };

            string jsonRequest = JsonSerializer.Serialize(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {apiKey}");
            request.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"OpenAI API Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
            }

            using var responseStream = await response.Content.ReadAsStreamAsync();
            using var document = await JsonDocument.ParseAsync(responseStream);

            var content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return content?.Trim() ?? throw new Exception("No content returned by OpenAI.");
        }

        public static async Task<string> TestMinimalCallAsync()
        {
            string apiKey = Secrets.GetOpenAIApiKey();

            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {
                    new { role = "system", content = "Say OK" },
                    new { role = "user", content = "Say OK" }
                },
                max_tokens = 1,
                temperature = 0
            };

            string jsonRequest = JsonSerializer.Serialize(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {apiKey}");
            request.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"OpenAI API Test Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
            }

            using var responseStream = await response.Content.ReadAsStreamAsync();
            using var document = await JsonDocument.ParseAsync(responseStream);

            var content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return content?.Trim() ?? throw new Exception("No content returned by OpenAI test.");
        }

        public static async Task<string> GenerateStoryJsonAsync()
        {
            string apiKey = Secrets.GetOpenAIApiKey();
            string prompt = Prompts.GenerateStory;

            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {
            new { role = "system", content = "You are a tool for generating structured story data for Skyrim mods. Return only raw JSON with no explanation, formatting, or markdown syntax like ```json." },
            new { role = "user", content = prompt }
        },
                temperature = 0.6
            };

            string jsonRequest = JsonSerializer.Serialize(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {apiKey}");
            request.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"OpenAI API Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
            }

            using var responseStream = await response.Content.ReadAsStreamAsync();
            using var document = await JsonDocument.ParseAsync(responseStream);

            var content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return content?.Trim() ?? throw new Exception("No content returned by OpenAI.");
        }

        public static async Task<string> SendPromptAsync(string prompt)
        {
            string apiKey = Secrets.GetOpenAIApiKey();

            var requestBody = new
            {
                model = "gpt-4o",
                messages = new[]
                {
            new { role = "system", content = "You are a logic unit for a Skyrim mystery game. Return only raw JSON with no explanation, formatting, or markdown syntax." },
            new { role = "user", content = prompt }
        },
                temperature = 0.4
            };

            string jsonRequest = JsonSerializer.Serialize(requestBody);

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {apiKey}");
            request.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"OpenAI API Error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
            }

            using var responseStream = await response.Content.ReadAsStreamAsync();
            using var document = await JsonDocument.ParseAsync(responseStream);

            var content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return content?.Trim() ?? throw new Exception("No content returned by OpenAI.");
        }

    }
}