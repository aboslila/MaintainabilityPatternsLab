using AfterApp.Interfaces;

namespace AfterApp.Strategies
{
    public class LenientValidationStrategy : IValidationStrategy
    {
        public int MaxPromptLength => 500;
    }
}