using AfterApp;

namespace AfterApp.Interfaces
{
    public interface IAiService
    {
        AiResponse Process(AiRequest request);
    }
}