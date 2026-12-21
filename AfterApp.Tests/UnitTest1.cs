using System;
using Xunit;
using AfterApp;
using AfterApp.Adapters;
using AfterApp.Chain;
using AfterApp.Decorators;
using AfterApp.Factories;
using AfterApp.Interfaces;
using AfterApp.Strategies;

namespace AfterApp.Tests
{
    public class AiServicePatternTests
    {
        [Fact]
        public void EmptyPromptValidator_EmptyPrompt_ThrowsArgumentException()
        {
            var validator = new EmptyPromptValidator();
            var request = new AiRequest { Prompt = "" };
            Assert.Throws<ArgumentException>(() => validator.Validate(request));
        }

        [Fact]
        public void LengthPromptValidator_TooLongPrompt_ThrowsArgumentException()
        {
            var strategy = new StrictValidationStrategy();
            var validator = new LengthPromptValidator(strategy);
            var request = new AiRequest { Prompt = new string('a', 101) };
            Assert.Throws<ArgumentException>(() => validator.Validate(request));
        }

        [Fact]
        public void ValidationAiDecorator_ValidPrompt_CallsInnerService()
        {
            var fakeInner = new FakeAiService();
            var validator = new EmptyPromptValidator();
            var decorator = new ValidationAiDecorator(fakeInner, validator);

            decorator.Process(new AiRequest { Prompt = "Hello AI" });

            Assert.Equal(1, fakeInner.CallCount);
        }

        [Fact]
        public void LoggingAiDecorator_CallsInnerService()
        {
            var fakeInner = new FakeAiService();
            var decorator = new LoggingAiDecorator(fakeInner);

            decorator.Process(new AiRequest { Prompt = "Hello" });

            Assert.Equal(1, fakeInner.CallCount);
        }

        [Fact]
        public void MockAiAdapter_ReturnsSuccessResponse()
        {
            var adapter = new MockAiAdapter();
            var response = adapter.Process(new AiRequest { Prompt = "Test" });

            Assert.True(response.Success);
            Assert.Contains("Test", response.Output);
        }

        [Fact]
        public void AiServiceFactory_ProductionPipeline_ValidatesEmptyPrompt()
        {
            var service = AiServiceFactory.CreateProduction();
            var request = new AiRequest { Prompt = "" };

            Assert.Throws<ArgumentException>(() => service.Process(request));
        }

        private class FakeAiService : IAiService
        {
            public int CallCount { get; private set; }
            public AiResponse Process(AiRequest request)
            {
                CallCount++;
                return new AiResponse { Output = "fake", Success = true };
            }
        }
    }
}