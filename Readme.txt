1. Prereqs: .NET 8 SDK, SQL Server (or LocalDB), Visual Studio / VS Code.
2. Update appsettings.json with your SQL Server connection string.
3. Create DB: run SQL/hims_schema.sql or use EF Core migrations.
- To create migrations: dotnet ef migrations add Init && dotnet ef database update
4. Build & Run: dotnet run
5. API docs available at /swagger when running in Development.
6. For production: configure secrets (connection strings), enable HTTPS, configure IIS/NGINX or deploy to Azure App Service.


Notes: This starter focuses on core domain + services. Add authentication (ASP.NET Identity or JWT) before production.