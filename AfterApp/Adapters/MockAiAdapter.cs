using AfterApp;
using AfterApp.Interfaces;

namespace AfterApp.Adapters
{
    // Adapter converts LegacyAiEngine to IAiService
    public class MockAiAdapter : IAiService
    {
        private readonly LegacyAiEngine _legacy = new();

        public AiResponse Process(AiRequest request)
        {
            string output = _legacy.Generate(request.Prompt);
            return new AiResponse { Output = output, Success = true };
        }
    }
}