# SchoolSystem

A school management API built with **ASP.NET Core 10** and **SQL Server**. It manages subjects and students, creates a login account for every student with ASP.NET Core Identity, and is designed to grow into teachers, enrollments, and attendance.

> 🚧 **Work in progress.** Subjects and Students are done. Teachers are being built now.

![Swagger UI](docs/images/Swagger.png)
![Sample response](docs/images/Swagger2.png)

## Features

**Subjects**
- Create, read, update, and delete subjects
- Initial subjects are seeded from a JSON file on first run

**Students**
- Create, read, update, and delete students
- Creating a student also creates their user account and gives it the `Student` role
- Both steps run in one database transaction: if the account fails, no student is saved

**Accounts and roles**
- ASP.NET Core Identity with three roles: `Admin`, `Teacher`, `Student`
- Roles and an admin user are seeded on startup (admin credentials come from configuration, not the code)
- Password rules: at least 8 characters and one number; duplicate emails are rejected

**Error handling**
- A global middleware turns exceptions into one JSON error format
- `404` for missing items, `400` for invalid requests, and a generic message for `500` so internal details never leak

```json
{ "statusCode": 404, "message": "Student with ID 7 was not found." }
```

## Tech stack

| Layer | Technology |
|---|---|
| API | ASP.NET Core 10 Web API, Swagger |
| Data | Entity Framework Core 10, SQL Server |
| Auth | ASP.NET Core Identity, roles |
| Mapping | AutoMapper |

## Architecture

The solution follows an Onion-style layering. Each layer only depends on the ones inside it:

```
Core/
  DomainLayer               Entities, repository and unit-of-work contracts, domain exceptions
  ServiceAbstractionLayer   Service contracts used by the controllers (ISubjectService, IStudentService)
  ServiceLayer              Business logic, AutoMapper profiles, ServiceManager
Infrastructure/
  Persistence               DbContext, entity configurations, migrations, seeding, repositories
  Presentation              Controllers
Shared/                     DTOs, enums, role constants, error model
SchoolSystem/               Host: Program.cs, exception middleware, DI setup
```

- **Generic Repository + Unit of Work:** one repository class works for every entity, and the Unit of Work saves changes and manages transactions.
- **ServiceManager:** controllers get one dependency and reach every service through it.
- **DTOs only:** controllers never return entities directly.

## Database design

![ERD](docs/images/erd.png)

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/Subjects` | All subjects |
| `GET` | `/api/Subjects/{id}` | One subject |
| `POST` | `/api/Subjects` | Create a subject |
| `PUT` | `/api/Subjects/{id}` | Update a subject |
| `DELETE` | `/api/Subjects/{id}` | Delete a subject |
| `GET` | `/api/Students` | All students |
| `GET` | `/api/Students/{id}` | One student |
| `POST` | `/api/Students` | Create a student and their user account |
| `PUT` | `/api/Students/{id}` | Update a student |
| `DELETE` | `/api/Students/{id}` | Delete a student |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local install or Docker)

### 1. Set the secrets

The connection string and the admin account are kept out of the repository with user secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=SchoolSystemDb;User Id=sa;Password=<YourStrongPassword>;TrustServerCertificate=True" --project SchoolSystem
dotnet user-secrets set "AdminUser:Email" "admin@school.com" --project SchoolSystem
dotnet user-secrets set "AdminUser:Password" "<AdminPassword1>" --project SchoolSystem
```

### 2. Run the API

```bash
cd SchoolSystem
dotnet run
```

On startup the app applies any pending migrations and seeds the roles, the admin user, and the subjects. Swagger is at `http://localhost:5182/swagger`.

## Roadmap

- [x] Subjects CRUD
- [x] Students CRUD with user accounts
- [x] Global error handling
- [ ] Teachers (in progress, with the Specification pattern)
- [ ] Enrollments and Attendance
- [ ] DTO validation
- [ ] JWT login and role-based authorization
- [ ] Pagination and filtering
