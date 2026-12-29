# Presentation — Topic 44

## Slide 1: Title
- **Title:** Using the Decorator Pattern to Add Logging and Validation to AI Services in C#
- **Students:** Abdullah Mohammed Abuslaila (`09231122`) & Ahmed Miftah Al-Ajili (`09231026`)
- **Course:** Software Design Patterns
- **Solution:** `MaintainabilityPatternsLab` (.NET 10.0, C#)

> **Presenter Note:** Introduce the topic and explain that the goal is to measure how applying classic design patterns improves maintainability, extensibility, and testability for an AI service wrapper in C#.

---

## Slide 2: Problem
- Monolithic `AiMonolithProcessor` mixes **validation**, **logging**, and **legacy AI engine call** inside a single `ProcessPrompt` method.
- Hard to unit test individual responsibilities in isolation.
- Violates **SRP** (Single Responsibility Principle) and **OCP** (Open/Closed Principle).
- Lower measured maintainability: **`BeforeApp` Maintainability Index = 68**.

> **Presenter Note:** Show `BeforeApp/Program.cs` briefly and highlight that adding a new validation rule or swapping the AI engine forces editing the core method directly.

---

## Slide 3: Solution (Design Patterns Applied)
- **Decorator** (`LoggingAiDecorator`, `ValidationAiDecorator`) — dynamically wraps `IAiService` to add logging and validation without changing the core adapter.
- **Chain of Responsibility** (`EmptyPromptValidator` → `LengthPromptValidator`) — runs validation rules sequentially and independently.
- **Strategy** (`StrictValidationStrategy` / `LenientValidationStrategy`) — swaps prompt length limits (100 vs 500 characters) cleanly.
- **Adapter** (`MockAiAdapter` + `LegacyAiEngine`) — adapts incompatible `Generate(string)` to `IAiService.Process(AiRequest)`.
- **Factory Method** (`AiServiceFactory`) — centralizes assembly of the decorated pipeline.
- **Facade** (`AiGatewayFacade`) — exposes one simple `ProcessPrompt(string)` method to clients.

> **Presenter Note:** Point to the Class Diagram in `docs/UML.md` to illustrate how interfaces decouple every layer.

---

## Slide 4: Request Flow
- `Form1` (`AfterApp.UI`) → `AiGatewayFacade.ProcessPrompt(prompt)`
- → `ValidationAiDecorator.Process(request)`
- → Validator Chain (`EmptyPromptValidator` → `LengthPromptValidator` with `StrictValidationStrategy`)
- → `LoggingAiDecorator.Process(request)` (logs start)
- → `MockAiAdapter.Process(request)` → `LegacyAiEngine.Generate(prompt)`
- → `LoggingAiDecorator` (logs finish) → `AiResponse { Output, Success }` back to UI.

> **Presenter Note:** Show the Sequence Diagram in `docs/UML.md`, covering both the valid prompt path and early rejection via `ArgumentException`.

---

## Slide 5: Evaluation (Code Metrics)
- **Code Metrics Comparison (`BeforeApp` vs `AfterApp` only):**
  - `BeforeApp` Maintainability Index: **68**
  - `AfterApp` Maintainability Index: **88** (**+20 points**)
  - `AfterApp.Tests` Maintainability Index: **84**
- Complexity is distributed across small, focused classes.
- Loose coupling via interfaces (`IAiService`, `IPromptValidator`, `IValidationStrategy`).
- *Note:* `AfterApp.UI` is intentionally excluded from the Code Metrics comparison screenshots so the comparison stays strictly `BeforeApp` vs `AfterApp`.

> **Presenter Note:** Emphasize that both versions implement the exact same behavior while achieving a +20 Maintainability Index gain.

---

## Slide 6: Testability & Change Impact
- **6 / 6 xUnit tests pass** in `AfterApp.Tests` (validators, decorators, adapter, and factory pipeline).
- Each component can be tested independently using lightweight fakes (`FakeAiService`).
- **Adding a new decorator** (e.g., Retry or Caching) = create one new class + one line in `AiServiceFactory`; zero edits to existing core classes.
- **Replacing the mock AI with a real provider** = add a new `IAiService` adapter only.

> **Presenter Note:** Mention how `AfterApp.Tests` tests `EmptyPromptValidator`, `LengthPromptValidator`, `ValidationAiDecorator`, `LoggingAiDecorator`, `MockAiAdapter`, and `AiServiceFactory.CreateProduction()`.

---

## Slide 7: UI Demo & Conclusion
- **`AfterApp.UI`** is a separate Windows Forms project (`net10.0-windows`) referencing `AfterApp`.
- Calls **only** `AiServiceFactory.CreateProduction()` and `AiGatewayFacade.ProcessPrompt(...)` — zero pattern logic leaked into the UI.
- **Live Demo Cases:**
  1. Valid prompt (`Explain the Decorator pattern in one sentence`) → displays AI response and status `Success`.
  2. Empty prompt → clears output and shows `Validation error: Prompt cannot be empty`.
  3. Over 100 characters → clears output and shows max length validation error (`Validation error: Prompt exceeds max length of 100`).
- **Conclusion:** Combining Decorator with supporting GoF patterns delivers cleaner architecture, stronger maintainability (+20 MI), better testability, and safe extensibility.

> **Presenter Note:** Run the three demo inputs live, then invite questions from the instructor and audience.
