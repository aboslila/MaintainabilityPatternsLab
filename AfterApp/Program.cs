using System;
using AfterApp.Facade;
using AfterApp.Factories;

var service = AiServiceFactory.CreateFromEnvironment();
var facade = new AiGatewayFacade(service);

Console.WriteLine("Type a prompt and press Enter (type 'exit' to quit):");

while (true)
{
    string? prompt = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(prompt) ||
        prompt.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    try
    {
        var response = facade.ProcessPrompt(prompt);

        if (response.Success)
            Console.WriteLine($"AI: {response.Output}");
        else
            Console.WriteLine($"Error: {response.Output}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Validation error: {ex.Message}");
    }

    Console.WriteLine();
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();