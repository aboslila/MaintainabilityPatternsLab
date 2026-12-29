using System;
using AfterApp.Adapters;
using AfterApp.Chain;
using AfterApp.Decorators;
using AfterApp.Interfaces;
using AfterApp.Strategies;

namespace AfterApp.Factories
{
    public static class AiServiceFactory
    {
        private const string GroqBaseUrl = "https://api.groq.com/openai/v1/";
        private const string GroqDefaultModel = "openai/gpt-oss-120b";

        private const string OpenRouterBaseUrl = "https://openrouter.ai/api/v1/";
        private const string OpenRouterDefaultModel = "meta-llama/llama-3.1-8b-instruct:free";

        /// <summary>
        /// Offline pipeline using the MockAiAdapter.
        /// Used by unit tests and as a fallback when no API key is set.
        /// </summary>
        public static IAiService CreateProduction()
        {
            return BuildPipeline(new MockAiAdapter());
        }

        /// <summary>
        /// Online pipeline using any OpenAI-compatible provider
        /// (Groq, OpenRouter, etc.).
        /// </summary>
        public static IAiService CreateOnlineAi(
            string apiKey,
            string model = GroqDefaultModel,
            string baseUrl = GroqBaseUrl)
        {
            IAiService adapter = new OpenAiCompatibleAdapter(apiKey, model, baseUrl);
            return BuildPipeline(adapter);
        }

        /// <summary>
        /// Online if GROQ_API_KEY or OPENROUTER_API_KEY is set in the environment;
        /// otherwise falls back to the offline MockAiAdapter.
        /// </summary>
        public static IAiService CreateFromEnvironment()
        {
            string? groqKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
            if (!string.IsNullOrWhiteSpace(groqKey))
            {
                return CreateOnlineAi(groqKey, GroqDefaultModel, GroqBaseUrl);
            }

            string? openRouterKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
            if (!string.IsNullOrWhiteSpace(openRouterKey))
            {
                return CreateOnlineAi(openRouterKey, OpenRouterDefaultModel, OpenRouterBaseUrl);
            }

            return CreateProduction();
        }

        /// <summary>
        /// Shared decorator + validator chain that wraps any IAiService core
        /// (mock or online).
        /// Order: ValidationAiDecorator (outer) -> LoggingAiDecorator -> core.
        /// </summary>
        private static IAiService BuildPipeline(IAiService coreService)
        {
            IValidationStrategy strategy = new StrictValidationStrategy();

            var emptyValidator = new EmptyPromptValidator();
            var lengthValidator = new LengthPromptValidator(strategy);
            emptyValidator.SetNext(lengthValidator);

            IAiService service = new LoggingAiDecorator(coreService);
            service = new ValidationAiDecorator(service, emptyValidator);

            return service;
        }
    }
}