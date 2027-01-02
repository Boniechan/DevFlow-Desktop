# DevFlow Desktop

> **Status: In Progress — Active Development**

<p align="center">
  <img src="docs/assets/devflow-logo.webp" alt="DevFlow Desktop logo" width="220" />
</p>

<p align="center">
  A desktop project-management and team-collaboration application built with C# and WPF.
</p>

DevFlow aims to provide a centralized workspace for managing projects, organizing tasks, tracking progress, and supporting team collaboration. The application is still under active development, so features, architecture, and the user interface may change as implementation progresses.

## Technology Stack

- **Language:** C#
- **Desktop UI:** WPF (Windows Presentation Foundation)
- **Architecture:** MVVM and layered architecture
- **MVVM toolkit:** CommunityToolkit.Mvvm
- **Dependency injection:** Microsoft.Extensions.DependencyInjection
- **Backend:** Supabase
- **Database:** Supabase-hosted PostgreSQL
- **Authentication:** Supabase Auth
- **Authorization:** PostgreSQL Row Level Security (RLS)

> Update this section if any of these technologies or packages change during development.

## Solution Structure

```text
DevFlow/
├── DevFlow Desktop/          # WPF application, views, ViewModels, and navigation
├── DevFlow.Application/      # Use cases, service/repository interfaces, validation
├── DevFlow.Domain/           # Domain entities, enums, and business rules
└── DevFlow.Infrastructure/   # Supabase integration and repository implementations
```

### Project Responsibilities

- **DevFlow Desktop** — WPF windows, XAML views, ViewModels, navigation, and UI resources.
- **DevFlow.Application** — Application operations and contracts used by the UI.
- **DevFlow.Domain** — Core business concepts and rules, independent of WPF and Supabase.
- **DevFlow.Infrastructure** — External service integrations, Supabase client setup, and data access.

## Current Development Progress

The initial solution structure and application shell are being developed. The checklist below is a working status tracker; update it as each item is implemented and tested.

- [x] Create the initial Visual Studio solution and project structure
- [x] Configure project references and dependency injection
- [x] Build the main WPF application shell and sidebar navigation
- [x] Establish shared UI resources and styling
- [ ] Configure Supabase client access
- [ ] Implement authentication and session handling
- [ ] Implement project creation, viewing, editing, and archiving
- [ ] Implement issues and Kanban board workflows
- [ ] Add organization membership and role-aware access
- [ ] Add tests, error handling, and release documentation

## Getting Started

### Prerequisites

- Windows
- Visual Studio with the **.NET desktop development** workload
- A .NET SDK compatible with the target framework used by the solution
- A Supabase project for backend development

### Open the Project

1. Clone or download this repository.
2. Open the solution (`.sln`) in Visual Studio.
3. Restore NuGet packages.
4. Confirm that project references follow the architecture described above.
5. Build the solution.
6. Run **DevFlow Desktop** as the startup project.

### Supabase Configuration

The WPF application is intended to use a Supabase project URL and a publishable key to communicate with Supabase. For local development, configuration can be supplied through `App.config` if the application uses `System.Configuration.ConfigurationManager`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <appSettings>
    <add key="SupabaseUrl" value="YOUR_SUPABASE_URL" />
    <add key="SupabasePublishableKey" value="YOUR_SUPABASE_PUBLISHABLE_KEY" />
  </appSettings>
</configuration>
```

Read the values using the setting names:

```csharp
var supabaseUrl = ConfigurationManager.AppSettings["SupabaseUrl"];
var publishableKey = ConfigurationManager.AppSettings["SupabasePublishableKey"];
```

**Security notes:**

- Never include a Supabase `service_role` key or secret key in a desktop application.
- Publishable keys are intended for client applications, but they do not replace authorization.
- Enable and test Row Level Security (RLS) on tables exposed through the Supabase API.
- Never commit passwords, access tokens, or other private credentials to source control.
- Values shipped in `App.config` can be inspected by users. Treat them as configuration, not as a place for secrets.

## Architecture Guidelines

- Keep UI logic in ViewModels rather than code-behind where practical.
- Keep WPF-specific code in `DevFlow Desktop`.
- Keep domain entities and business rules independent of UI and database technologies.
- Define repository and service interfaces in the Application layer; implement them in Infrastructure.
- Use asynchronous operations for network requests so the UI remains responsive.
- Handle loading, empty, success, and error states in the UI.
- Enforce data access in Supabase policies, not only by hiding controls in the UI.

## Planned Features

- User sign-in and sign-out
- Workspace and organization management
- Project dashboard and project CRUD
- Issues, priorities, assignments, and labels
- Sprint planning and Kanban workflow
- Team membership and role management
- Activity history and notifications

These features are planned and may not be available in the current build.

## Development Status

**DevFlow is not yet complete and remains in active development.** The project structure and implementation plan are being established, and features should be considered unfinished until they are implemented and tested.

Feedback and suggestions are welcome as the project evolves.
