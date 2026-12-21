using System;
using AfterApp;
using AfterApp.Interfaces;

namespace AfterApp.Chain
{
    public class EmptyPromptValidator : IPromptValidator
    {
        private IPromptValidator? _next;

        public void SetNext(IPromptValidator next) => _next = next;

        public void Validate(AiRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
                throw new ArgumentException("Prompt cannot be empty");

            _next?.Validate(request);
        }
    }
}