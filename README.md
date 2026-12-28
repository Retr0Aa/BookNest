# BookNest

BookNest is a cross-platform desktop reading journal built with .NET 10, Avalonia UI, Entity Framework Core, and SQL Server. Guests can browse the book catalog; signed-in users can track their reading; administrators can manage the shared catalog.

## Features

- Browse, search, and filter books by genre.
- Register, sign in, and sign out. Passwords are stored as PBKDF2 hashes.
- Create, view, edit, and delete personal reading entries with a status and notes.
- Manage books and genres from the admin panel.
- Seed data includes three genres and twelve books.

Reading entries are associated with the signed-in user. Users can only edit or delete their own entries. Admin-only catalog operations also check the user's admin role in the service layer.

## Project structure

- `BookNest.Data` contains the EF Core models, database context, entity configurations, and migrations.
- `BookNest` contains the Avalonia desktop UI, authentication and catalog services, and admin account setup.

The data model is `Genre → Book → ReadingEntry`, with each reading entry also linked to its owner (`User`). The current user is kept in memory and the app starts in guest mode after each restart.

## Requirements

- .NET 10 SDK
- SQL Server available locally or at a configured connection string

## Configure and run

Set the SQL Server connection and admin account in User Secrets. The admin username below is the configured account name; set a private password locally. Passwords are intentionally not stored in this README or in `appsettings.json`.

```sh
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=BookNest;User ID=YOUR_SQL_LOGIN;Password=YOUR_SQL_PASSWORD;TrustServerCertificate=True;" --project BookNest/BookNest.App.csproj
dotnet user-secrets set "Admin:Username" "booknest-admin" --project BookNest/BookNest.App.csproj
dotnet user-secrets set "Admin:Password" "CHOOSE_A_STRONG_PRIVATE_PASSWORD" --project BookNest/BookNest.App.csproj
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef database update --project BookNest.Data/BookNest.Data.csproj --startup-project BookNest/BookNest.App.csproj
dotnet run --project BookNest/BookNest.App.csproj
```

On startup, BookNest creates the configured admin account if it does not exist. It does not promote an existing regular account. Admin configuration can also be supplied through `Admin__Username` and `Admin__Password` environment variables; `ConnectionStrings__Default` can replace the User Secrets connection string.

Migrations are applied manually with `dotnet ef database update`; the app does not apply migrations every time it starts.

## Migrations

The repository includes the initial schema migration and the admin-role migration. After changing a model, create and apply a migration from the solution directory:

```sh
dotnet ef migrations add MigrationName --project BookNest.Data/BookNest.Data.csproj --startup-project BookNest/BookNest.App.csproj
dotnet ef database update --project BookNest.Data/BookNest.Data.csproj --startup-project BookNest/BookNest.App.csproj
```
