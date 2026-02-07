# Setup Guide (Frontend + Backend)

## Prerequisites
- .NET SDK (6/7/8) installed
- Node.js + npm installed
- SQL Server (LocalDB or full SQL Server)
- Optional: `dotnet-ef` tool for migrations

## Backend Setup
1. Update connection string in `Backend/appsettings.json` and/or `Backend/appsettings.Development.json`.
2. Restore packages:

```powershell
cd Backend
dotnet restore
```

3. Run the API:

```powershell
cd Backend
dotnet run
```

Swagger will open automatically in the browser when the backend starts.

## Database Migrations (EF Core)
Install the EF CLI tool if not installed:

```powershell
dotnet tool install --global dotnet-ef
```

From the repo root (or `Backend` folder), run:

Create a new migration:

```powershell
dotnet ef migrations add InitialCreate -p Backend/Backend.csproj -s Backend/Backend.csproj
```

Apply migrations to the database:

```powershell
dotnet ef database update -p Backend/Backend.csproj -s Backend/Backend.csproj
```

If you are already inside `Backend`:

```powershell
dotnet ef migrations add InitialCreate
```

```powershell
dotnet ef database update
```

## Frontend Setup (Angular)
1. Install dependencies:

```powershell
cd Frontend
npm install
```

2. Run the app:

```powershell
cd Frontend
npm start
```

The frontend should be available at `http://localhost:4200`.

## Common Ports
- Backend: `http://localhost:5272` (from `Backend/Properties/launchSettings.json`)
- Frontend: `http://localhost:4200`
