# Logistics 3-Tier Project

Full-stack logistics sample using:

- Angular frontend
- ASP.NET Core Web API backend
- SQL Server database
- ADO.NET data access
- JWT authentication
- Excel, Word, and PDF export from Angular

## Structure

```text
backend/
  src/
    Logistics.Api/             API/controllers/JWT setup
    Logistics.Application/     Services, DTOs, contracts
    Logistics.Domain/          Business entities
    Logistics.Infrastructure/  ADO.NET repositories/security helpers
database/
  LogisticsDb.sql              SQL Server database script
frontend/
  logistics-client/            Angular app
```

## Database

Run `database/LogisticsDb.sql` in SQL Server Management Studio or Azure Data Studio.

Default login:

- Email: `admin@logistics.local`
- Password: `Admin@123`

## Backend

Update the connection string in:

`backend/src/Logistics.Api/appsettings.json`

Then run:

```powershell
cd backend/src/Logistics.Api
dotnet restore
dotnet run
```

API default URL: `https://localhost:7044` or `http://localhost:5044`

## Frontend

```powershell
cd frontend/logistics-client
npm install
npm start
```

Angular default URL: `http://localhost:4200`

If your API uses a different URL, update `frontend/logistics-client/src/app/core/api.config.ts`.

