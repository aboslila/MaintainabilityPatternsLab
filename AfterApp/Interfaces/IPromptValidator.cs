using AfterApp;

namespace AfterApp.Interfaces
{
    public interface IPromptValidator
    {
        void Validate(AiRequest request);
        void SetNext(IPromptValidator next);
    }
}