# RailpenTest

A small ASP.NET Core 8 MVC app built as a technical exercise for a pension portal. It lets you browse pension members, view their fund allocations, and reassign them to different funds.

## Stack

- .NET 8 / ASP.NET Core MVC
- Entity Framework Core with SQLite
- Bootstrap 5 (bundled via libman)

## Getting started

```bash
git clone <repo>
cd RailpenTest
dotnet run --project RailpenTest
```

The database is created and seeded automatically on first run. No migrations step needed.

Browse to `https://localhost:{port}` — it opens directly on the members list.

## Project layout

```
Controllers/
  MembersController   – list and detail views
  FundsController     – fund reassignment flow
Data/
  AppDbContext        – EF Core context
  DbSeeder            – seed data (members + funds)
Models/               – Member, Fund, MemberFundAssignment
Services/             – MemberService, FundService (business logic)
ViewModels/           – view-specific DTOs
Views/                – Razor views
```

## Notes

`NOTES.md` covers how the app could be deployed to Azure (App Service, SQL Database, Key Vault, etc.) if it were taken to production.
