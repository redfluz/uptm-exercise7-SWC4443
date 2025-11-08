# UPTM Exercise 7 - SWC4443

Solution containing backend, frontend, domain projects and a database dump.

## Projects and files
- uptm-exercise7.sln
- backend/
  - backend.csproj (TargetFramework: net9.0)
  - Program.cs
  - appsettings.json (contains DefaultConnection)
  - backend_controller.http (example requests)
  - Controllers/, Data/, Services/, Properties/, note.md
- frontend/
  - frontend.csproj (TargetFramework: net9.0)
  - Program.cs
  - appsettings.json (contains BackendApi)
  - Pages/, Services/, Properties/, wwwroot/
- domain/
  - domain.csproj (TargetFramework: net9.0)
  - Entities/
- database/
  - backup.sql (MariaDB dump with `categories` and `products`)

## Details
- All projects target net9.0.
- backend/backend.csproj includes:
  - Microsoft.AspNetCore.OpenApi
  - MySql.Data.EntityFramework
  - Pomelo.EntityFrameworkCore.MySql
  - Swashbuckle packages
- backend/appsettings.json default connection:
  server=localhost;port=3306;database=backenddb;user=youtuber;password=123456
- frontend/appsettings.json BackendApi:
  http://localhost:5270/api
- backend/Program.cs registers EF Core DbContext with UseMySql(connectionString, ServerVersion.AutoDetect(...)), adds Swagger and maps controllers.
- database/backup.sql header indicates MariaDB (11.8.2) and contains CREATE TABLE + INSERT for `categories` and `products`.
- backend/backend_controller.http contains ready HTTP requests and expects backend at http://localhost:5270.

## Requirements
- .NET SDK that supports net9.0
- MySQL-compatible server (MariaDB or MySQL) for the provided SQL dump
- Recommended editors/IDEs: Visual Studio, Visual Studio Code (C# extension), or JetBrains Rider
- Tools for testing: curl, httpie, or REST client extension

## Setup and run

1. Clone
   git clone https://github.com/redfluz/uptm-exercise7-SWC4443.git
   cd uptm-exercise7-SWC4443

2. Verify .NET SDK
   dotnet --info  (ensure net9.0 support)

3. Import database (example using mysql client)
   mysql -u root -p -e "CREATE DATABASE IF NOT EXISTS backenddb;"
   mysql -u root -p backenddb < database/backup.sql
   - Either create a DB user matching backend/appsettings.json or edit backend/appsettings.json to match your credentials.

   Security note: appsettings.json contains plaintext credentials. Do not use these values in production; prefer environment variables or secrets.

4. Restore and build
   dotnet restore
   dotnet build

5. Run backend (examples)
   dotnet run --project backend --urls "http://localhost:5270"
   - Swagger UI: http://localhost:5270/swagger

6. Run frontend
   dotnet run --project frontend
   - frontend/appsettings.json expects backend at http://localhost:5270/api

7. Test endpoints
   - Use backend/backend_controller.http with a REST client or use curl:
     curl http://localhost:5270/api/categories

## Environment variable example
- Windows (PowerShell)
  $env:ConnectionStrings__DefaultConnection = "server=...;port=3306;database=...;user=...;password=..."
- Linux/macOS
  export ConnectionStrings__DefaultConnection="server=...;port=3306;database=...;user=...;password=..."

Environment variables override appsettings.json.

## Troubleshooting
- Missing connection string: Program.cs throws if DefaultConnection is not present—check backend/appsettings.json or environment variables.
- EF Core / MySQL provider errors: check Pomelo and MySql.Data.EntityFramework compatibility with your DB server version.
- Port conflicts: change port via --urls when running.
- SDK mismatch: install .NET SDK that supports net9.0.

## Important files to inspect first
- backend/backend.csproj
- backend/appsettings.json
- backend/Program.cs
- backend/backend_controller.http
- database/backup.sql
- frontend/appsettings.json

## Issues and contributions
- Use GitHub Issues to report problems or request changes.
- Pull requests are accepted.
