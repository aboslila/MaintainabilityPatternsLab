using AfterApp;
using AfterApp.Interfaces;

namespace AfterApp.Facade
{
    public class AiGatewayFacade
    {
        private readonly IAiService _service;

        public AiGatewayFacade(IAiService service) => _service = service;

        public AiResponse ProcessPrompt(string prompt)
        {
            return _service.Process(new AiRequest { Prompt = prompt });
        }
    }
}