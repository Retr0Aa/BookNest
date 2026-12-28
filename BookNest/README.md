# BookNest - Reading Journal

BookNest is a .NET 10 console application built with Entity Framework Core and SQL Server. Guests can browse, search, and filter the book catalog. Registered users can keep a personal reading journal with a status and notes.

## Projects and features

- `BookNest.Data` contains the `User`, `Genre`, `Book`, and `ReadingEntry` models, EF Core configurations, the database context, and migrations.
- `BookNest` is the console app. It implements registration, sign-in/sign-out, catalog browsing, search, filtering, and CRUD operations for personal reading entries.
- Passwords are stored as PBKDF2 hashes, never as plain text.
- Users can view and change only their own reading entries. `UserId` is assigned from the signed-in user.
- The initial catalog contains 3 genres and 12 books.

The current user is kept in memory only. The application starts as a guest after each restart.

## Setup and run

Install the .NET 10 SDK and make SQL Server available at `localhost,1433`, or configure a different connection string. Store credentials locally with User Secrets instead of putting them in `appsettings.json`:

```sh
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=BookNest;User ID=YOUR_LOGIN;Password=YOUR_PASSWORD;TrustServerCertificate=True;" --project BookNest/BookNest.App.csproj
dotnet ef database update --project BookNest.Data/BookNest.Data.csproj --startup-project BookNest/BookNest.App.csproj
dotnet run --project BookNest/BookNest.App.csproj
```

Alternatively, set `ConnectionStrings__Default` in the environment. Apply the included initial migration once before the first run; the app does not apply migrations on startup.

## Migrations

Install `dotnet-ef` if needed. The initial migration is included. When you change the data model, create a migration and apply it from the solution directory:

```sh
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef migrations add MigrationName --project BookNest.Data/BookNest.Data.csproj --startup-project BookNest/BookNest.App.csproj
dotnet ef database update --project BookNest.Data/BookNest.Data.csproj --startup-project BookNest/BookNest.App.csproj
```
