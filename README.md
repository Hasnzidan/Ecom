# Ecom — ASP.NET Core E-Commerce Web API

A modular E-Commerce RESTful Web API built with **.NET 8**, **Entity Framework Core**, and **SQL Server**, structured around **Layered Clean Architecture** principles for maintainability, testability, and separation of concerns.

---

## Architecture Overview

The solution is split into three decoupled projects with clear dependency direction (`API -> Infrastructure -> Core`):

```text
Ecom.sln
├── Ecom.core/              # Domain Entities, DTOs, Repository & Service Interfaces
│   ├── Entites/
│   ├── DTO/
│   ├── Services/
│   └── interfaces/
├── Ecom.infrastructure/    # EF Core DbContext, Repositories, File Providers & DI Registration
│   ├── Data/
│   ├── Repositries/
│   └── infrastructureRegestration.cs
└── Ecom.API/               # ASP.NET Core Web API, Controllers, AutoMapper Profiles & Swagger
    ├── Controllers/        # BaseController, CategoriesController, ProductsController
    ├── Mapping/
    ├── Helper/
    └── Program.cs
```

---

## Key Features

- **Clean Layered Architecture:** Strict separation between domain contracts (`Ecom.core`), data access (`Ecom.infrastructure`), and HTTP presentation (`Ecom.API`).
- **Repository Pattern & Dependency Injection:** Centralized infrastructure service registration via extension methods (`infrastructureRegestration.cs`).
- **Catalog Management:** REST endpoints for managing **Products** and **Categories** with DTO mapping.
- **Object Mapping:** Automated entity-to-DTO projection using **AutoMapper**.
- **Interactive API Documentation:** Built-in **Swagger / OpenAPI** UI via `Swashbuckle.AspNetCore`.
- **File Handling Support:** Physical file provider integration for managing product assets under `wwwroot`.

---

## Tech Stack

| Layer | Technologies |
| :--- | :--- |
| **Framework** | `.NET 8.0` · `ASP.NET Core Web API` |
| **ORM & Database** | `Entity Framework Core 8` · `SQL Server` |
| **Mapping & Docs** | `AutoMapper 13` · `Swashbuckle (Swagger / OpenAPI)` |
| **Architecture** | `Clean Architecture` · `Repository Pattern` · `Dependency Injection` |

---

## Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Setup & Run

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Hasnzidan/Ecom.git
   cd Ecom
   ```

2. **Configure the database connection:**
   Update the connection string inside `Ecom.API/appsettings.json` (or `appsettings.Development.json`) to point to your local SQL Server instance.

3. **Apply Entity Framework Core migrations:**
   ```bash
   dotnet ef database update --project Ecom.infrastructure --startup-project Ecom.API
   ```

4. **Run the API:**
   ```bash
   dotnet run --project Ecom.API
   ```

5. **Explore endpoints via Swagger UI:**
   Navigate to `https://localhost:<port>/swagger` once the application is running.

---

## Author

**Hassan Zidan** — Software Engineer (.NET Full-Stack & AEC/BIM Developer)  
[GitHub](https://github.com/Hasnzidan) · [LinkedIn](https://linkedin.com/in/hasnzidan)
