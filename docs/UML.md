# UML Diagrams — Topic 44

**Topic:** Using the Decorator Pattern to Add Logging and Validation to AI Services in C#

Paste any Mermaid code block below into [mermaid.live](https://mermaid.live) if you want PNG/SVG exports for slides. GitHub renders them automatically.

---

## Class Diagram (Mermaid)

```mermaid
classDiagram
    class Form1 {
        -AiGatewayFacade _aiGateway
        +Form1()
        -btnGenerate_Click(object?, EventArgs)
        -btnClear_Click(object?, EventArgs)
    }

    class IAiService {
        <<interface>>
        +Process(AiRequest request) AiResponse
    }

    class MockAiAdapter {
        -LegacyAiEngine _legacy
        +Process(AiRequest request) AiResponse
    }

    class LegacyAiEngine {
        +Generate(string text) string
    }

    class LoggingAiDecorator {
        -IAiService _inner
        +LoggingAiDecorator(IAiService inner)
        +Process(AiRequest request) AiResponse
    }

    class ValidationAiDecorator {
        -IAiService _inner
        -IPromptValidator _validator
        +ValidationAiDecorator(IAiService inner, IPromptValidator validator)
        +Process(AiRequest request) AiResponse
    }

    class IPromptValidator {
        <<interface>>
        +Validate(AiRequest request) void
        +SetNext(IPromptValidator next) void
    }

    class EmptyPromptValidator {
        -IPromptValidator? _next
        +SetNext(IPromptValidator next) void
        +Validate(AiRequest request) void
    }

    class LengthPromptValidator {
        -IValidationStrategy _strategy
        -IPromptValidator? _next
        +LengthPromptValidator(IValidationStrategy strategy)
        +SetNext(IPromptValidator next) void
        +Validate(AiRequest request) void
    }

    class IValidationStrategy {
        <<interface>>
        +MaxPromptLength int
    }

    class StrictValidationStrategy {
        +MaxPromptLength int
    }

    class LenientValidationStrategy {
        +MaxPromptLength int
    }

    class AiServiceFactory {
        <<static>>
        +CreateProduction() IAiService
        -BuildPipeline(IAiService coreService) IAiService
    }

    class AiGatewayFacade {
        -IAiService _service
        +AiGatewayFacade(IAiService service)
        +ProcessPrompt(string prompt) AiResponse
    }

    class AiRequest {
        +Prompt string
        +Model string
    }

    class AiResponse {
        +Output string
        +Success bool
    }

    Form1 --> AiGatewayFacade : uses
    Form1 ..> AiServiceFactory : creates pipeline via
    IAiService <|.. MockAiAdapter
    IAiService <|.. LoggingAiDecorator
    IAiService <|.. ValidationAiDecorator
    MockAiAdapter --> LegacyAiEngine
    LoggingAiDecorator --> IAiService : wraps
    ValidationAiDecorator --> IAiService : wraps
    ValidationAiDecorator --> IPromptValidator
    IPromptValidator <|.. EmptyPromptValidator
    IPromptValidator <|.. LengthPromptValidator
    EmptyPromptValidator --> IPromptValidator : next
    LengthPromptValidator --> IPromptValidator : next
    LengthPromptValidator --> IValidationStrategy
    IValidationStrategy <|.. StrictValidationStrategy
    IValidationStrategy <|.. LenientValidationStrategy
    AiServiceFactory ..> MockAiAdapter : creates
    AiServiceFactory ..> LoggingAiDecorator : creates
    AiServiceFactory ..> ValidationAiDecorator : creates
    AiServiceFactory ..> EmptyPromptValidator : creates
    AiServiceFactory ..> LengthPromptValidator : creates
    AiServiceFactory ..> StrictValidationStrategy : creates
    AiGatewayFacade --> IAiService
    IAiService ..> AiRequest
    IAiService ..> AiResponse
```

---

## Sequence Diagram (Mermaid)

### Offline Production Pipeline Request Flow

```mermaid
sequenceDiagram
    actor User
    participant UI as Form1 (AfterApp.UI)
    participant Factory as AiServiceFactory
    participant Facade as AiGatewayFacade
    participant ValDec as ValidationAiDecorator
    participant EmptyVal as EmptyPromptValidator
    participant LengthVal as LengthPromptValidator
    participant Strategy as StrictValidationStrategy
    participant LogDec as LoggingAiDecorator
    participant Adapter as MockAiAdapter
    participant Legacy as LegacyAiEngine

    Note over UI,Factory: Initialization (Form1 constructor)
    UI->>Factory: CreateProduction()
    Factory-->>UI: IAiService (Validation -> Logging -> MockAiAdapter)
    UI->>Facade: new AiGatewayFacade(productionService)

    Note over User,Legacy: When user clicks "Generate AI Response"
    User->>UI: Click btnGenerate (prompt)
    UI->>Facade: ProcessPrompt(prompt)
    Facade->>ValDec: Process(new AiRequest { Prompt = prompt })
    ValDec->>EmptyVal: Validate(request)

    alt Prompt is null, empty, or whitespace
        EmptyVal-->>ValDec: throw ArgumentException("Prompt cannot be empty")
        ValDec-->>Facade: propagate ArgumentException
        Facade-->>UI: propagate ArgumentException
        UI-->>User: Clear txtOutput & show "Validation error: ..."
    else Prompt is not empty
        EmptyVal->>LengthVal: Validate(request)
        LengthVal->>Strategy: MaxPromptLength (100)
        Strategy-->>LengthVal: 100

        alt Prompt.Length > 100
            LengthVal-->>ValDec: throw ArgumentException("Prompt exceeds max length of 100")
            ValDec-->>Facade: propagate ArgumentException
            Facade-->>UI: propagate ArgumentException
            UI-->>User: Clear txtOutput & show "Validation error: ..."
        else Valid prompt (1..100 chars)
            LengthVal-->>EmptyVal: valid
            EmptyVal-->>ValDec: valid
            ValDec->>LogDec: Process(request)
            LogDec->>LogDec: Log start message
            LogDec->>Adapter: Process(request)
            Adapter->>Legacy: Generate(request.Prompt)
            Legacy-->>Adapter: "[AI RESPONSE] Generated answer for: ..."
            Adapter-->>LogDec: AiResponse { Output, Success = true }
            LogDec->>LogDec: Log finished message
            LogDec-->>ValDec: AiResponse
            ValDec-->>Facade: AiResponse
            Facade-->>UI: AiResponse
            UI-->>User: Show response.Output & status "Success"
        end
    end
```

---

## Extensibility Note

These diagrams focus on the offline pipeline composed by `AiServiceFactory.CreateProduction()`, which is the pipeline used by `AfterApp.UI` and `AfterApp.Tests`. Because all callers depend only on `IAiService`, additional providers (such as `OpenAiCompatibleAdapter` already present in `AfterApp/Adapters`) can be plugged into the exact same decorator, validation, and facade pipeline without modifying the UI or existing decorators.
