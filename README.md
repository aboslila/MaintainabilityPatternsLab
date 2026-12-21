# Using the Decorator Pattern to Add Logging and Validation to AI Services in C#

**Course:** Software Design Patterns  
**Topic:** 44 — Using the Decorator Pattern to Add Logging and Validation to AI Services in C#  
**Students:** Abdullah Mohammed Abuslaila (09231122) & [Teammate Name / ID]

---

## 1. Project Idea & Problem Statement

Integrating AI services in C# applications often results in monolithic code where prompt validation, logging, API calls, and error handling are mixed inside one method. This violates the Single Responsibility and Open/Closed principles, lowers maintainability, and makes unit testing difficult.

This project evaluates the impact of the **Decorator Pattern** (supported by patterns from the course lectures) on the **maintainability and testability** of an AI service pipeline in C#.

- **`BeforeApp` (Baseline / Monolithic):**  
  A single `AiMonolithProcessor` class with one `ProcessPrompt` method containing validation (`if/else`), logging (`Console.WriteLine`), and a hardcoded simulated legacy AI call.

- **`AfterApp` (Refactored with Design Patterns):**  
  The exact same business behavior, refactored into small, single-responsibility components using only patterns covered in the course slides:
  - **Decorator Pattern** — `LoggingAiDecorator` and `ValidationAiDecorator` wrap `IAiService` dynamically.
  - **Chain of Responsibility** — `EmptyPromptValidator` → `LengthPromptValidator`.
  - **Strategy Pattern** — `StrictValidationStrategy` (max 100 chars) / `LenientValidationStrategy` (max 500 chars).
  - **Adapter Pattern** — `MockAiAdapter` adapts the incompatible `LegacyAiEngine` to `IAiService`.
  - **Factory Method** — `AiServiceFactory.CreateProduction()` composes the decorated pipeline.
  - **Facade Pattern** — `AiGatewayFacade.ProcessPrompt()` exposes one simple method to the client.

---

## 2. Design Patterns Used (Course Material Mapping)

| Pattern | Category (Lecture Slide) | Classes in Project | Purpose |
| :--- | :--- | :--- | :--- |
| **Decorator** | Structural (#04) | `LoggingAiDecorator`, `ValidationAiDecorator` | Add logging and validation dynamically around `IAiService` without modifying core adapter |
| **Adapter** | Structural (#01) | `MockAiAdapter`, `LegacyAiEngine` | Convert legacy/incompatible `Generate(string)` API into `IAiService.Process(AiRequest)` |
| **Facade** | Structural (#05) | `AiGatewayFacade` | Provide a single simplified entry point `ProcessPrompt(string)` hiding the pipeline |
| **Factory Method** | Creational (#02) | `AiServiceFactory` | Centralize construction of the decorated pipeline (adapter + decorators + validator chain) |
| **Strategy** | Behavioral (#02) | `IValidationStrategy`, `StrictValidationStrategy`, `LenientValidationStrategy` | Encapsulate interchangeable prompt-length validation rules |
| **Chain of Responsibility** | Behavioral (#05) | `IPromptValidator`, `EmptyPromptValidator`, `LengthPromptValidator` | Process validation checks sequentially and independently |

---

## 3. Architecture & Request Flow

```text
Program.cs
   │
   ▼
AiServiceFactory.CreateProduction()
   │  builds:
   │   EmptyPromptValidator ──► LengthPromptValidator(StrictValidationStrategy)
   │   MockAiAdapter (wraps LegacyAiEngine)
   │   LoggingAiDecorator (inner)
   │   ValidationAiDecorator (outer, uses validator chain)
   ▼
AiGatewayFacade.ProcessPrompt(prompt)
   │
   ▼
ValidationAiDecorator.Process(AiRequest)
   │  ├── validator chain (Empty -> Length)
   │  └── delegates to inner IAiService
   ▼
LoggingAiDecorator.Process(AiRequest)
   │  ├── logs start
   │  ├── delegates to inner IAiService
   │  └── logs finish
   ▼
MockAiAdapter.Process(AiRequest)
   │  └── calls LegacyAiEngine.Generate(prompt)
   ▼
AiResponse { Output, Success }