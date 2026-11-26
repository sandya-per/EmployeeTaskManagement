# Employee & Task Management Application

A lightweight web application to manage employees and their assigned tasks, built using **ASP.NET Core 8 Web API, SQLite, Entity Framework Core, and Vanilla JavaScript**.

## Features

- Create, view, update and delete tasks.
- Assign tasks to employees.
- Search tasks by title.
- Filter tasks by status and employee.
- Server-side pagination.
- Employee management.
- Input validation and error handling.
- RESTful API with Swagger documentation.

## Business Rules

- Tasks follow the workflow: `Pending → InProgress → Completed`.
- Completed tasks cannot be reassigned.
- Completed tasks cannot change status.
- Every task must be assigned to a valid employee.

## Technologies Used

| Component | Technology |
|---|---|
| Backend | ASP.NET Core 8 Web API |
| Database | SQLite |
| ORM | Entity Framework Core |
| Frontend | HTML, CSS, JavaScript |
| API Testing | Swagger |
| Automated Testing | xUnit |

## Getting Started

**Prerequisites:** .NET 8 SDK and Git.

Clone the repository:

```bash
cd EmployeeTaskManagement
```

Restore dependencies and run the application:

```bash
dotnet restore
dotnet run --project src/EmployeeTaskManagement.Api
```

Open the local URL displayed in the terminal.

- Application: `/`
- Swagger API documentation: `/swagger`

The SQLite database is created automatically when the application starts.

## Run Automated Tests

```bash
dotnet test
```

## Project Structure

```text
EmployeeTaskManagement/
├── src/
│   └── EmployeeTaskManagement.Api/
│       ├── Controllers/
│       ├── Models/
│       ├── Data/
│       └── wwwroot/
├── tests/
│   └── EmployeeTaskManagement.Tests/
└── README.md
```

## Database

The application uses SQLite with Entity Framework Core. The database schema is created automatically on first startup using `EnsureCreated()`.

---

**Project:** Employee & Task Management Application  
**Framework:** .NET 8  
**Database:** SQLite
