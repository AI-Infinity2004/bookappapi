# BookCart API (Updated)

This is a clean, working ASP.NET Core 8 Web API for your Book App with Swagger and JWT auth configured.

## How to run

1. Install .NET SDK 8.0
2. Restore & run
   ```bash
   dotnet restore
   dotnet run
   ```
3. The app will open Swagger at `/swagger` (redirects from `/`).

## Default users
- admin@bookcart.test / admin123 (Admin)
- alice@test.com / alice123 (Customer)

## Notes
- Uses SQLite (`bookcart.db`) for quick setup. Change `appsettings.json` ConnectionStrings if you prefer SQL Server.
- Data is auto-created & seeded on first run.
