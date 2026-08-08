# HelpDesk Management System (ASP.NET Core .NET 8)

A complete, production-grade Help Desk Ticket Management System built with **ASP.NET Core (.NET 8)** adhering strictly to standard clean software architecture practices.

---

## 🌟 Architecture & Key Features

The solution `HelpDeskManagement.sln` consists of **three decoupled projects**:

1. **`HelpDesk.Api` (RESTful Web API)**:
   - **Entity Framework Core (Code-First)** with SQL Server connection string & DbContext setup.
   - **Repository Pattern**: `IRepository<T>`, `ITicketRepository`, and `TicketRepository`.
   - **Swagger / OpenAPI** documentation enabled (`/swagger`).
   - **REST APIs**: Full CRUD operations + Status filtering endpoint (`/api/tickets/status/{status}`).
   - **Global Exception Handling Middleware** for standardized error responses.
   - **Automatic Data Seeder**: Automatically initializes database schema and populates sample tickets on startup.

2. **`HelpDesk.Mvc` (ASP.NET Core MVC Web Application)**:
   - **Service Layer (`HttpClient`)**: Communicates with the API **exclusively through `ITicketApiService` / `TicketApiService`** using DI typed `HttpClient`. **No direct database access.**
   - **Dashboard**: Interactive metrics cards displaying total, open, closed, and in-progress tickets.
   - **Bootstrap 5 UI**: Styled with responsive cards, custom badges for Priority & Status, drop-downs, and search filter controls.
   - **CRUD Views**: `Index` (Dashboard & List), `Details`, `Create`, `Edit`, `Delete` confirmation view.
   - **Validation & Exception Handling**: Model validation summaries, toast notifications, client-side & server-side validation.

3. **`HelpDesk.Tests` (xUnit + Moq Unit Testing Suite)**:
   - **API Controller Tests**: Mocking `ITicketRepository` with `Moq` to verify HTTP status codes, DTO mappings, and response contracts.
   - **Repository Tests**: Using **EF Core InMemory** database provider to verify entity persistence and custom LINQ filters.
   - **Service Layer Tests**: Using `Mock<HttpMessageHandler>` to test `TicketApiService` deserialization and error scenarios.
   - **MVC Controller Tests**: Mocking `ITicketApiService` to test ActionResults, ViewModels, and navigation flow.

---

## 📁 Repository Structure

```
HelpDeskManagement/
 ├── HelpDesk.Api/                  # Web API Project
 │    ├── Controllers/              # TicketsController (REST API endpoints)
 │    ├── Data/                     # HelpDeskDbContext & DbInitializer
 │    ├── DTOs/                     # TicketCreateDto, TicketUpdateDto, TicketResponseDto
 │    ├── Middleware/               # GlobalExceptionMiddleware
 │    ├── Migrations/               # EF Core Code First Migrations
 │    ├── Models/                   # Ticket domain entity & Enums
 │    ├── Repositories/             # IRepository, ITicketRepository & TicketRepository
 │    ├── Program.cs                # DI registrations & Web API middleware configuration
 │    └── appsettings.json          # SQL Server connection string
 │
 ├── HelpDesk.Mvc/                  # MVC Client Application
 │    ├── Controllers/              # TicketsController & HomeController
 │    ├── Models/                   # TicketViewModels & DashboardViewModel
 │    ├── Services/                 # ITicketApiService & TicketApiService (HttpClient)
 │    ├── Views/                    # Tickets (Index, Details, Create, Edit, Delete) & Shared (_Layout)
 │    ├── Program.cs                # DI setup & Typed HttpClient configuration
 │    └── appsettings.json          # ApiSettings:BaseUrl configuration
 │
 ├── HelpDesk.Tests/                # xUnit + Moq Unit Tests
 │    ├── ApiTests/                 # TicketsApiControllerTests & TicketRepositoryTests
 │    └── MvcTests/                 # TicketApiServiceTests & TicketsMvcControllerTests
 │
 ├── HelpDeskManagement.sln         # Visual Studio Solution File
 ├── .gitignore                     # Git ignore rules for .NET
 └── README.md                      # Documentation
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server / LocalDB (or any SQL Server instance)

### 1. Clone & Restore Dependencies
```bash
git clone <repository-url>
cd "Help Desk Management System"
dotnet restore
```

### 2. Database Migration & Setup
The project uses Entity Framework Core Code-First with SQL Server. The default connection string targets LocalDB:
`Server=(localdb)\mssqllocaldb;Database=HelpDeskDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

> **Note**: When you launch `HelpDesk.Api`, the application automatically runs `context.Database.EnsureCreated()` and seeds initial sample tickets!

To apply EF Core migrations manually using EF Core tools:
```bash
dotnet ef database update --project HelpDesk.Api
```

---

## 🏃 Running the Application

### Option A: Run API and MVC via CLI

1. **Start the API (`HelpDesk.Api`)**:
```bash
dotnet run --project HelpDesk.Api
```
*The API will start at `http://localhost:5241` (Swagger UI: `http://localhost:5241/swagger`).*

2. **Start the MVC Web App (`HelpDesk.Mvc`)** in a separate terminal:
```bash
dotnet run --project HelpDesk.Mvc
```
*The MVC dashboard will open at `http://localhost:5290` or the port assigned by ASP.NET Core.*

---

## 🧪 Running Unit Tests

Execute all xUnit unit tests across API, Repository, Service Layer, and MVC Controllers:
```bash
dotnet test
```

---

## 📡 API Reference (`HelpDesk.Api`)

| HTTP Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/tickets` | Retrieve all tickets |
| `GET` | `/api/tickets/{id}` | Retrieve a ticket by ID |
| `GET` | `/api/tickets/status/{status}` | Filter tickets by status (`Open`, `InProgress`, `Resolved`, `Closed`) |
| `POST` | `/api/tickets` | Create a new ticket |
| `PUT` | `/api/tickets/{id}` | Update an existing ticket |
| `DELETE` | `/api/tickets/{id}` | Delete a ticket by ID |

---

## 📄 License
This project is open-source and intended for production showcase.
