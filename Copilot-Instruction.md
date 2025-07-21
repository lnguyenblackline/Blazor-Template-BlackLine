# Project coding standards

## General C# Coding Standards
- Use `var` only when the type is obvious; otherwise, use explicit types.
- Keep line length under 120 characters.
- Use consistent indentation and always include braces (`{}`) even for single-line statements.
- Group `using` directives with `System.*` first, then others in alphabetical order.

## Naming Conventions
- Use `PascalCase` for component names, classes, methods, and properties.
- Use `camelCase` for parameters and local variables.
- Prefix private fields with `_` (e.g., `_userService`).
- Blazor component files must match the component class name (e.g., `MyComponent.razor` must contain `MyComponent`).

## Design Patterns & Architecture
- Follow the SOLID principles.
- Prefer composition over inheritance.
- Use Dependency Injection for decoupling and testability.
- Apply appropriate design patterns such as Repository, Strategy, Factory, and Adapter where applicable.
- Follow Clean Architecture when structuring large applications.

## Blazor-Specific Best Practices
- Split large components into smaller, reusable child components.
- Use `@code { }` instead of `@functions { }`.
- Keep UI markup and C# logic separate when complexity grows (e.g., use partial classes).
- Avoid directly mutating bound parameters (`[Parameter]`) in child components.
- Use `EventCallback<T>` instead of `Action` or custom delegates for parameter events.
- Use `CascadingParameter` for passing data like authentication state, theme, or culture.
- Prefer `OnInitializedAsync()` over `OnInitialized()` when using `await`.

## Component Architecture
- Organize components by domain/feature in folders (e.g., `Pages/`, `Components/`, `Shared/`).
- Follow the MVU or MVVM pattern when the state becomes complex.
- Use `@inject` for dependency injection rather than service locators.
- Prefer `RenderFragment` over `MarkupString` unless you need raw HTML rendering.

##  Performance Best Practices
- Minimize re-rendering by using `ShouldRender()` or conditional UI logic.
- Use `@key` in `@foreach` loops to help Blazor track DOM elements.
- Avoid using `async void`; use `async Task` instead.
- Dispose components that use resources by implementing `IDisposable`.
- Avoid unnecessary allocations (e.g., avoid `ToList()` unless required).
- Use `Span<T>` and `Memory<T>` when working with slices of data.
- Prefer `ValueTask` over `Task` in performance-critical async methods.
- Avoid boxing/unboxing and excessive object creation in loops or hot paths.

## Security Guidelines
- Never trust client-side validation�always validate on the server.
- Avoid exposing sensitive logic or secrets in `.razor` files.
- Use `Microsoft.AspNetCore.Components.Authorization` for secure user authentication and role checking.
- Use proper encoding when injecting raw HTML or third-party content.
- Validate all input, especially data coming from clients or external sources.
- Avoid hardcoded credentials or API keys. Use secrets management or configuration files.
- Sanitize and encode output to prevent XSS or injection attacks.
- Use secure algorithms for hashing and encryption (e.g., SHA-256, AES-GCM).

## Reusability and Maintainability
- Prefer `RenderFragment` parameters to allow child content injection (similar to slot in other frameworks).
- Isolate reusable logic in services or base classes.
- Use feature-based folders to group pages, components, and services.

## Code Quality and Maintainability
- Keep methods small and focused; one method should do one thing only.
- Avoid magic numbers and strings—use constants or enums.
- Prefer modern C# features such as:
  - Pattern matching
  - Null-coalescing operators (`??`, `??=`)
  - `switch` expressions
  - Records and value types
  - Expression-bodied members
- Make sure build always passes.

## Error Handling and Logging
- Do not silently catch or suppress exceptions.
- Catch only specific exception types when possible.
- Use exception filters and `when` clauses to improve readability.
- Use logging frameworks (e.g., Serilog, Microsoft.Extensions.Logging) for structured logging.

## Testability
- Favor interfaces and abstractions over concrete types.
- Use dependency injection and mocking libraries for unit tests.
- Avoid static classes when testability is important.
- Write unit tests using MSTest with clear Arrange/Act/Assert structure.

## General .NET Testability Guidelines
- Follow the Arrange-Act-Assert pattern in unit tests.
- Ensure all services are injected through interfaces.
- Avoid static classes unless stateless and pure utility.
- Keep logic out of the UI layer when possible for easier testing.