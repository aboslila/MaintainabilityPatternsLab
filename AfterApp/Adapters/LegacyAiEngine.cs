namespace AfterApp.Adapters
{
    // Simulates an incompatible legacy/third-party AI engine
    public class LegacyAiEngine
    {
        public string Generate(string text) => $"[AI RESPONSE] Generated answer for: {text}";
    }
}