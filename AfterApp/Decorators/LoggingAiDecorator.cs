using System;
using AfterApp;
using AfterApp.Interfaces;

namespace AfterApp.Decorators
{
    public class LoggingAiDecorator : IAiService
    {
        private readonly IAiService _inner;
        public LoggingAiDecorator(IAiService inner) => _inner = inner;

        public AiResponse Process(AiRequest request)
        {
            Console.WriteLine($"[LOG] Processing prompt: {request.Prompt}");
            var response = _inner.Process(request);
            Console.WriteLine("[LOG] AI processing finished.");
            return response;
        }
    }
}