using AfterApp.Interfaces;

namespace AfterApp.Strategies
{
    public class StrictValidationStrategy : IValidationStrategy
    {
        public int MaxPromptLength => 100;
    }
}