
# Employee & Task Management Application

A lightweight employee/task tracker built with ASP.NET Core 8 Web API, EF Core + SQLite, and a Vanilla JavaScript frontend.

## Requirements
- .NET 8 SDK
- Git (for repository submission)
- Any modern browser

## Run locally
```bash
git clone <your-repository-url>
cd EmployeeTaskManagement
dotnet restore
dotnet run --project src/EmployeeTaskManagement.Api
```
Open the local URL printed by `dotnet run`. The application UI is served at `/`; Swagger is available at `/swagger`.

The SQLite database (`employee-tasks.db`) is created automatically on first run and seeded with two sample employees. To reset sample data, stop the app and delete that database file.

## Test
```bash
dotnet test
```

## API overview
- `GET /api/employees` — list employees
- `POST /api/employees` — create employee
- `GET /api/tasks?search=&status=&employeeId=&page=1&pageSize=10` — filter and paginate
- `GET /api/tasks/{id}` — task details
- `POST /api/tasks` — create task
- `PUT /api/tasks/{id}` — edit task / assignment
- `PATCH /api/tasks/{id}/status` — advance task status
- `DELETE /api/tasks/{id}` — delete task

## Business rules
1. Status workflow is strictly `Pending -> InProgress -> Completed`.
2. A completed task cannot be reassigned or have its status changed.
3. A task must reference an existing employee.

## Validation and error handling
The API validates required title/employee fields, page bounds, and status transitions. It uses 400 for invalid input, 404 for missing tasks, 409 for conflicts, 201 for creation, and 204 for successful updates/deletes.

## Database
SQLite is used for a zero-configuration local setup. EF Core creates the schema on startup with `EnsureCreated()`. For a production deployment, replace this with versioned EF Core migrations.

## Project structure
- `src/EmployeeTaskManagement.Api/Models` — entities and status enum
- `src/EmployeeTaskManagement.Api/Data` — EF Core DbContext
- `src/EmployeeTaskManagement.Api/Controllers` — REST endpoints
- `src/EmployeeTaskManagement.Api/wwwroot` — browser UI
- `tests/EmployeeTaskManagement.Tests` — automated business/API controller tests

## Before submission
1. Run the app and verify create, filter, advance, edit and delete flows.
2. Run `dotnet test`.
3. Create a GitHub repository and push this folder.
4. Replace `<your-repository-url>` in this README with the actual URL.
5. Be prepared to explain the workflow rule, pagination query, SQLite choice, and test coverage in the technical discussion.
