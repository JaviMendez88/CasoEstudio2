# CasoEstudio2

Summary
-------
CasoEstudio2 is a multi-project .NET 10 solution that demonstrates a layered architecture for web APIs (Inventory and Orders) plus shared Business Logic (BLL) and Data Access (DAL) projects. The solution is implemented using ASP.NET Core Web API projects and includes support for EF Core, AutoMapper, OpenAPI (Swagger), and other cross-cutting libraries.

Solution structure
------------------
- CasoEstudio2.slnx — Visual Studio solution file
- Inventory.API/ — Inventory Web API (ASP.NET Core)
- Orders.API/ — Orders Web API (ASP.NET Core)
- Inventory.API.BLL/ — Business logic for Inventory
- Inventory.API.DAL/ — Data access for Inventory (EF Core)
- Orders.API.BLL/ — Business logic for Orders
- Orders.API.DAL/ — Data access for Orders (EF Core)

Key technologies
---------------
- Target framework: .NET 10 (net10.0)
- ASP.NET Core Web API (Razor Pages also present in the workspace)
- Entity Framework Core 10 (Microsoft.EntityFrameworkCore)
- Microsoft.EntityFrameworkCore.SqlServer for SQL Server provider
- AutoMapper for DTO <-> domain mapping
- Microsoft.AspNetCore.OpenApi for minimal OpenAPI/Swagger integration
- Microsoft.OpenApi (pinned to a non-vulnerable version) as a dependency used by OpenAPI packages
- Scalar.AspNetCore for opinionated startup helpers (used in template)

Architecture and patterns
-------------------------
- Layered architecture: API -> BLL -> DAL
  - API projects expose HTTP endpoints, perform request validation and map DTOs
  - BLL projects implement business rules, orchestrate operations and perform domain validation
  - DAL projects encapsulate EF Core DbContext, repositories and migrations
- Dependency injection is used across layers (built-in ASP.NET Core DI)
- AutoMapper profiles live alongside BLL/API projects to centralize mapping
- Configuration is provided via appsettings.json and environment overrides

Database and migrations
-----------------------
- Each DAL project configures an EF Core DbContext targeting SQL Server
- Connection strings are stored in appsettings.Development.json or in environment variables
- Use dotnet-ef or Visual Studio Package Manager Console to add/apply migrations:
  - dotnet ef migrations add Initial --project Inventory.API.DAL --startup-project Inventory.API
  - dotnet ef database update --project Inventory.API.DAL --startup-project Inventory.API

Running the solution
--------------------
1. Open the solution in Visual Studio 2026 or use the dotnet CLI.
2. Restore packages: dotnet restore
3. Build: dotnet build
4. Run a specific API (e.g., Inventory.API): dotnet run --project Inventory.API
5. Open the Swagger/OpenAPI UI (when enabled) at the configured launch URL (typically /swagger).

Security and dependency notes
-----------------------------
- A transitive dependency (Microsoft.OpenApi 2.0.0) had a known vulnerability. The solution pins Microsoft.OpenApi to a patched version to mitigate that advisory. Keep package versions up to date and run `dotnet list package --vulnerable` regularly.

Contributing
------------
- Follow the layered boundaries: API code should not depend on DAL directly. Use BLL interfaces where appropriate.
- Add unit tests for BLL and DAL behaviors. Keep controllers thin and delegate logic to BLL.

Support
-------
If you need help building or running the solution, open an issue in the repository with the OS, .NET SDK version, and the project you tried to run.

License
-------
This project does not include a license file by default. Add a LICENSE if you plan to publish.
