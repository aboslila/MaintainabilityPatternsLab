using System;

namespace BeforeApp
{
    public class AiMonolithProcessor
    {
        public string ProcessPrompt(string prompt)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt cannot be empty");

            if (prompt.Length > 100)
                throw new ArgumentException("Prompt is too long (max 100 chars)");

            // Logging
            Console.WriteLine($"[LOG] Processing prompt: {prompt}");

            // Simulated legacy AI engine call hardcoded
            string response = $"[AI RESPONSE] Generated answer for: {prompt}";

            Console.WriteLine("[LOG] AI processing finished.");
            return response;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var processor = new AiMonolithProcessor();
            try
            {
                Console.WriteLine(processor.ProcessPrompt("Explain design patterns in C#"));
                Console.WriteLine(processor.ProcessPrompt("What is the Decorator pattern?"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}