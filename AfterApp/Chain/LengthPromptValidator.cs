using System;
using AfterApp;
using AfterApp.Interfaces;

namespace AfterApp.Chain
{
    public class LengthPromptValidator : IPromptValidator
    {
        private readonly IValidationStrategy _strategy;
        private IPromptValidator? _next;

        public LengthPromptValidator(IValidationStrategy strategy) => _strategy = strategy;

        public void SetNext(IPromptValidator next) => _next = next;

        public void Validate(AiRequest request)
        {
            if (request.Prompt.Length > _strategy.MaxPromptLength)
                throw new ArgumentException($"Prompt exceeds max length of {_strategy.MaxPromptLength}");

            _next?.Validate(request);
        }
    }
}