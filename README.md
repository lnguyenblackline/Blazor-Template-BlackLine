# Blazor-Template

A clean, scalable Blazor solution template following modern C# and Blazor best practices. This template is designed for enterprise-grade web applications, emphasizing maintainability, testability, and security.

## Features
- **Layered Architecture:** Clean separation of Domain, Infrastructure, Application, and WebUI projects.
- **SOLID Principles:** Codebase follows SOLID and Clean Architecture guidelines.
- **Dependency Injection:** Built-in DI for services and repositories.
- **DTOs & Repositories:** Organized DTOs and repository patterns for data access.
- **Blazor Best Practices:** Component structure, naming conventions, and performance optimizations.
- **Security:** Server-side validation, secure authentication, and safe handling of sensitive data.
- **Testability:** Interfaces, abstractions, and MSTest-ready structure.

## Project Structure
```
Application.sln
Application/        # Application layer (services, DTOs, interfaces)
Domain/             # Domain layer (entities, business logic)
Infrastructure/     # Infrastructure layer (data access, DI, migrations)
WebUI/              # Blazor Web UI (components, pages, wwwroot)
```

## Coding Standards
See `Copilot-Instruction.md` for detailed coding standards, including:
- Naming conventions (PascalCase, camelCase, private field prefix)
- Using directives order
- Component and folder organization
- Error handling and logging
- Security guidelines
- Testability and unit test patterns

## Getting Started
1. **Restore NuGet Packages:**
   ```pwsh
   dotnet restore Application.sln
   ```
2. **Build the Solution:**
   ```pwsh
   dotnet build Application.sln
   ```
3. **Run the WebUI Project:**
   ```pwsh
   dotnet run --project WebUI/WebUI.csproj
   ```
4. **Open in Browser:**
   Navigate to the URL shown in the terminal (usually `https://localhost:5001`).
   Run the application with WebUI is mainproject. 
					Insert random info, we should get "User not found"
					In the database, we can try : // In Account.cs
									 Name = "Administrator",
									Email = "admin@admin.com",
									Password = "Admin@123",
									Policy = Policy.AdminPolicy
	If you logged in, it should let you into the homepage

## Customization
- Add new features by creating components in `WebUI/Components` and services in `Application/Service`.
- Use the provided folder structure for organizing by domain/feature.
- Follow the standards in `Copilot-Instruction.md` for all code contributions.

## Testing
- Write unit tests using MSTest.
- Place tests in a separate test project (not included by default).
- Use dependency injection and mocking for testable code.

## License
This template is provided as-is for internal and commercial use. Add your own license as needed.