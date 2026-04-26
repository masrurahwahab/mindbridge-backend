using System.Text;
using System.Text.Json;

namespace MindBridge.API.Services;

public class OpenAIService
{
    private readonly string? _apiKey;
    private readonly string _model;
    private readonly HttpClient _httpClient;
    private readonly Random _random = new();

    private static readonly string[] FallbackResponses = new[]
    {
        "I hear you. It sounds like you're carrying a lot right now. Would you like to talk more about what's on your mind?",
        "Thank you for sharing that with me. Your feelings are completely valid. What do you think might help you feel even a little better today?",
        "That takes courage to express. I'm here to listen without judgment. How long have you been feeling this way?",
        "I appreciate you opening up. Sometimes just naming our feelings can help us process them. What word would you use to describe how you feel right now?",
        "It's okay to not be okay. Let's take a moment together. What's one small thing that brought you comfort recently?",
        "I understand this is difficult. Remember, seeking support is a sign of strength, not weakness. Is there anything specific you'd like to explore?",
        "Your emotions are valid and important. Would it help to try a quick mindfulness exercise, or would you prefer to keep talking?",
        "I'm glad you're here. Every conversation is a step forward. What would feel most helpful for you right now?"
    };

    public OpenAIService(IConfiguration config)
    {
        _httpClient = new HttpClient();
        _apiKey = config["Gemini:ApiKey"];
        _model = config["Gemini:Model"] ?? "gemini-2.0-flash";
    }

    public async Task<string> GetChatResponseAsync(string userMessage, List<(string role, string content)>? history = null)
    {
        // Try Gemini API first
        if (!string.IsNullOrEmpty(_apiKey))
        {
            try
            {
                return await CallGeminiAsync(userMessage, history);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MindBridge] Gemini API failed: {ex.Message}. Using fallback responses.");
            }
        }

        // Fallback to built-in responses
        await Task.Delay(500); // Small delay to feel natural
        return FallbackResponses[_random.Next(FallbackResponses.Length)];
    }

    private async Task<string> CallGeminiAsync(string userMessage, List<(string role, string content)>? history)
    {
        var systemPrompt = @"You are MindBridge, a compassionate AI mental health companion. Listen empathetically, validate emotions, offer gentle support, and suggest healthy coping strategies. Never diagnose conditions or prescribe treatments. Keep responses to 2-4 sentences.";

        var contents = new List<object>();
        if (history != null)
        {
            foreach (var (role, content) in history)
            {
                contents.Add(new
                {
                    role = role == "assistant" ? "model" : "user",
                    parts = new[] { new { text = content } }
                });
            }
        }
        contents.Add(new { role = "user", parts = new[] { new { text = userMessage } } });

        var requestBody = new
        {
            system_instruction = new { parts = new[] { new { text = systemPrompt } } },
            contents,
            generationConfig = new { temperature = 0.7, maxOutputTokens = 300 }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";
        var json = JsonSerializer.Serialize(requestBody);
        var response = await _httpClient.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement.GetProperty("candidates")[0]
            .GetProperty("content").GetProperty("parts")[0]
            .GetProperty("text").GetString() ?? "I'm here for you.";
    }
}