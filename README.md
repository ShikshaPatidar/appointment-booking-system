
# Appointment Booking System

A backend **Appointment Booking System** built using **Clean Architecture**, designed to demonstrate real‑world backend development practices such as separation of concerns, testable business logic, and clean data access patterns.

This project focuses on **architecture, correctness, and maintainability**, rather than UI.

---

## Overview

The system provides RESTful APIs for:

- User registration and login (JWT authentication)
- Provider management
- Time slot creation and validation
- Appointment booking and cancellation
- Preventing overlapping slots and double bookings

---

## Architecture

The solution follows **Clean Architecture**, with a clear separation of responsibilities across layers:

```text
src/
├── AppointmentBookingSystem.Web            // API layer (controllers, Swagger)
├── AppointmentBookingSystem.Application    // Business logic & services
├── AppointmentBookingSystem.Domain         // Domain entities
├── AppointmentBookingSystem.Infrastructure // EF Core, repositories, DB access

```

## Layer Responsibilities

### Web
- HTTP endpoints
- Request/response models
- Swagger configuration

---

### Application
- Business rules and validation
- Application services
- Interfaces for repositories and external dependencies
- DTOs

---

### Domain
- Core entities (`User`, `Provider`, `TimeSlot`, `Appointment`)
- No external dependencies

---

### Infrastructure
- Entity Framework Core
- Repository implementations
- SQLite database access

---

## Authentication
- JWT‑based authentication
- Password hashing using `HMACSHA256`
- Authentication logic isolated in the Application layer
- Token generation abstracted behind an interface

---

## Business Rules Implemented
- A provider cannot have overlapping time slots
- Time slot end time must be after start time
- Time slots cannot be created in the past
- Appointments cannot be double‑booked
- A user cannot book overlapping appointments
- Providers must exist before creating time slots

---

## Testing Strategy

### Application Layer – Unit Tests
- Business logic is unit tested
- Dependencies are mocked
- No database or framework dependencies
- Fast, isolated, and deterministic

**Focus:** correctness of business rules.

---

### Domain Layer – No Direct Tests
- Domain layer currently contains simple entities (POCOs)
- No standalone business logic or invariants
- Entities are indirectly tested via Application and Infrastructure tests

---

### Infrastructure Layer – Repository Tests
- Repository behaviour validated using EF Core and SQLite
- Real queries and persistence are tested
- No mocking of `DbContext`

> Infrastructure tests validate **data access correctness**, not business logic.

---

## Technology Stack
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- JWT Authentication
- xUnit
- Moq
- Swagger / OpenAPI

---

## Running the Project

### Prerequisites
- .NET 8 SDK

---

### Apply Database Migrations

Before running the application for the first time, apply the EF Core migrations:

```bash
dotnet ef database update \
  --project src/AppointmentBookingSystem.Infrastructure \
  --startup-project src/AppointmentBookingSystem.Web
```

This will:

- Create the SQLite database file
- Create all required tables and constraints

---

## Running the API

Run the Web API using the command below:

```bash
dotnet run --project src/AppointmentBookingSystem.Web
```

Swagger will be available at:

```text
https://localhost:<port>/swagger
```


## Running Tests

Shelldotnet testShow more lines
This runs:

Application layer unit tests
Infrastructure repository tests (where included)


## Inspecting the Database (Optional)

SQLite stores data in a local file. Inspecting the database is optional and mainly useful during development.
Open the database:

```bash
Shellsqlite3 src/AppointmentBookingSystem.Web/bin/Debug/net8.0/AppointmentBookingSystem.dbShow more lines
```

List tables:
SQL.tablesShow more lines
Exit SQLite:
SQL.quitShow more lines

## Design Decisions

Clean Architecture chosen to enforce separation of concerns
Business rules placed in the Application layer for testability
Repositories abstract database access
Infrastructure kept isolated and replaceable
Testing prioritised at the business‑logic level
JWT Authentication is used for user authentication


## Future Improvements

Web API integration tests
Role‑based access control for admin features
Pagination and filtering
Richer domain behaviour
Docker support


## License
This project is intended for learning and portfolio purposes.

## Final Notes
This project demonstrates how backend systems are structured, tested, and evolved in real‑world scenarios. The emphasis is on clarity, correctness, and maintainability rather than feature quantity.