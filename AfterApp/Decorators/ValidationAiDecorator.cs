using AfterApp;
using AfterApp.Interfaces;

namespace AfterApp.Decorators
{
    public class ValidationAiDecorator : IAiService
    {
        private readonly IAiService _inner;
        private readonly IPromptValidator _validator;

        public ValidationAiDecorator(IAiService inner, IPromptValidator validator)
        {
            _inner = inner;
            _validator = validator;
        }

        public AiResponse Process(AiRequest request)
        {
            _validator.Validate(request);
            return _inner.Process(request);
        }
    }
}