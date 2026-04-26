namespace MindBridge.API.Services;

public class DistressDetectionService
{
    private static readonly string[] DistressKeywords = new[]
    {
        "kill myself", "suicide", "end my life", "want to die", "self-harm",
        "hurt myself", "no reason to live", "better off dead", "can't go on",
        "ending it all", "not worth living", "self harm", "cut myself"
    };

    public const string SafetyResponse = @"I hear you, and I want you to know that your feelings are valid. What you're going through sounds incredibly painful.

🚨 You are not alone. Please reach out for support:

• 988 Suicide & Crisis Lifeline: Call or text 988 (US)
• Crisis Text Line: Text HOME to 741741
• International Association for Suicide Prevention: https://www.iasp.info/resources/Crisis_Centres/
• Befrienders Worldwide: https://befrienders.org

A trained counselor is available 24/7 and can provide the support you deserve. Please reach out — you matter. 💙";

    public bool DetectDistress(string message)
    {
        var lower = message.ToLowerInvariant();
        return DistressKeywords.Any(keyword => lower.Contains(keyword));
    }
}