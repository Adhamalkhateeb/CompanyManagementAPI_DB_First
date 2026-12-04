# Company Management API
Academic ASP.NET Core Web API project: SQL Server, EF Core Database First, JWT authentication and Admin/User authorization. Targets .NET 10.

## Setup (Windows / Visual Studio or CLI)
1. Install .NET 10 SDK, SQL Server Express/Developer and SSMS. Open `Database/CompanyDB.sql` in SSMS and execute against the intended local SQL Server instance. It creates CompanyDB, constraints, and demo rows. Run it once on a fresh database; do not rerun against an existing populated database. No migrations are required.
2. Configure the SQL Server instance using user secrets, as shown below. Replace localhost with your instance name (for Express, localhost\SQLEXPRESS). Keep credentials out of Git.
3. In the project directory run PowerShell:

```powershell
dotnet user-secrets set 'ConnectionStrings:CompanyDB' 'Server=localhost;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True;'
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
dotnet user-secrets set 'Jwt:Key' ([Convert]::ToBase64String($bytes))
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
# Use dotnet tool update instead if already installed.
dotnet ef dbcontext scaffold 'Name=ConnectionStrings:CompanyDB' Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context CompanyContext --namespace CompanyManagementAPI.Models --no-onconfiguring --force
dotnet build
dotnet run --no-launch-profile --urls http://localhost:5080
```

**Database First:** The checked-in models have EF scaffolding-style mappings. The command above regenerates them using the actual database; review the diff before committing. Do not use migrations or EnsureCreated. The GitHub Actions workflow also creates a fresh SQL Server database, runs scaffolding, builds, and executes Postman tests; download its verification artifact for generated models and test evidence.

## Demo login
POST `/api/auth/login` with JSON `{"username":"admin","password":"AdminDemo!2026"}` or username `user`, password `UserDemo!2026`. These are intentionally public local-only demo accounts, not production credentials. The SQL seed stores salted ASP.NET Identity V3 password hashes. Response includes token, expiry and basic user data. Send `Authorization: Bearer <token>` on protected requests. Tokens expire after one hour.

## Routes
| Method | Path | Access |
|---|---|---|
| POST | /api/auth/login | Anonymous |
| GET | /api/employees | Admin/User |
| GET | /api/employees/{id} | Admin/User |
| GET | /api/employees/department/{departmentId} | Admin/User |
| POST | /api/employees | Admin |
| PUT | /api/employees/{id} | Admin |
| DELETE | /api/employees/{id} | Admin |
| GET | /api/departments | Admin/User |
| GET | /api/departments/{id} | Admin/User |
| POST | /api/departments | Admin |
| PUT | /api/departments/{id} | Admin |
| DELETE | /api/departments/{id} | Admin |

Department body: `{"name":"IT","description":"Technology"}`. Employee body: `{"name":"Sam","email":"sam@example.test","salary":5000,"departmentId":1}`. Creation returns 201 and Location; updates/deletes return 204. Invalid data 400, absent/invalid token 401, insufficient role 403, missing record 404, duplicate email or occupied department deletion 409. Department deletion is restricted to avoid accidental employee deletion. Employee salary has two decimal places and cannot be negative. No user-management API is required.

## Postman
Import `Postman/CompanyAPI.postman_collection.json` and run the entire collection in order against localhost:5080. It captures tokens and generated IDs automatically, checks status codes and removes records it creates. Use a fresh test database for clean evidence. Alternatively run `npx --yes newman@6 run Postman/CompanyAPI.postman_collection.json`.

## Submission and verification
The source is hosted at https://github.com/Adhamalkhateeb/CompanyManagementAPI. Check Actions and retain the scaffolded models and test evidence. The workflow uses disposable CI-only credentials, not production credentials. Local HTTP is intended only for testing; use HTTPS and secure deployment secrets outside local testing. The author reports successful local execution. The initial CI run failed before build because NuGet restore was missing; the updated workflow adds restore. Check the latest Actions results before claiming independent build or test success.

## Database relationships

```mermaid
erDiagram
    Departments ||--o{ Employees : contains
    Departments {
        int Id PK
        string Name
        string Description
    }
    Employees {
        int Id PK
        string Name
        string Email UK
        decimal Salary
        int DepartmentId FK
    }
    Users {
        int Id PK
        string Username UK
        string PasswordHash
        string Role
    }
```

## Project structure

- `Controllers/`: login and resource endpoints.
- `DTOs/`: request validation and response contracts.
- `Models/`: EF Core entities and context.
- `Database/`: schema and demo data.
- `Postman/`: 35 API requests and assertions.
- `.github/workflows/`: automated database and API verification.

