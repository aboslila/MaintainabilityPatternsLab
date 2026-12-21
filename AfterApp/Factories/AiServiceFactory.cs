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
        // Offline pipeline using MockAiAdapter (used by unit tests and demos without internet)
        public static IAiService CreateProduction()
        {
            return BuildPipeline(new MockAiAdapter());
        }

        // Online pipeline using any OpenAI-compatible provider (Groq, OpenRouter, etc.)
        public static IAiService CreateOnlineAi(
            string apiKey,
            string model = "openai/gpt-oss-120b",
            string baseUrl = "https://api.groq.com/openai/v1/")
        {
            IAiService adapter = new OpenAiCompatibleAdapter(apiKey, model, baseUrl);
            return BuildPipeline(adapter);
        }

        // Reads GROQ_API_KEY or OPENROUTER_API_KEY from environment.
        // If no key is found, it falls back to the offline mock adapter.
        public static IAiService CreateFromEnvironment()
        {
            string? groqKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
            if (!string.IsNullOrWhiteSpace(groqKey))
            {
                return CreateOnlineAi(
                    groqKey,
                    model: "openai/gpt-oss-120b",
                    baseUrl: "https://api.groq.com/openai/v1/");
            }

            string? openRouterKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
            if (!string.IsNullOrWhiteSpace(openRouterKey))
            {
                // Free model IDs end with :free; the free list may rotate.
                return CreateOnlineAi(
                    openRouterKey,
                    model: "meta-llama/llama-3.1-8b-instruct:free",
                    baseUrl: "https://openrouter.ai/api/v1/");
            }

            // No API key found -> fallback to mock so the app still runs.
            return CreateProduction();
        }

        private static IAiService BuildPipeline(IAiService coreService)
        {
            IValidationStrategy strategy = new StrictValidationStrategy();

            var emptyValidator = new EmptyPromptValidator();
            var lengthValidator = new LengthPromptValidator(strategy);
            emptyValidator.SetNext(lengthValidator);

            // Decorators: Logging inside, Validation outside
            IAiService service = new LoggingAiDecorator(coreService);
            service = new ValidationAiDecorator(service, emptyValidator);

            return service;
        }
    }
}