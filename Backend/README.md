# Backend Setup

## Run API
```powershell
cd Backend
dotnet restore
dotnet run
```

Swagger UI will open at `http://localhost:5272/`.

## EF Core Migrations
Install EF CLI (if not installed):

```powershell
dotnet tool install --global dotnet-ef
```

From repo root:

```powershell
dotnet ef migrations add InitialCreate -p Backend/Backend.csproj -s Backend/Backend.csproj
```

```powershell
dotnet ef database update -p Backend/Backend.csproj -s Backend/Backend.csproj
```

From `Backend` folder:

```powershell
dotnet ef migrations add InitialCreate
```

```powershell
dotnet ef database update
```
