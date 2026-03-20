
# Application setup instructions

This project is an ASP.NET Core Web API built with .NET 10, Entity Framework Core, JWT authentication, and Swagger.

## Prerequisites

- .NET SDK 10.0 or newer
- SQL Server (using Docker)
- EF Core CLI tools

Install EF tools (if needed):

```bash
dotnet tool install --global dotnet-ef
```

If already installed:

```bash
dotnet tool update --global dotnet-ef
```

## Setup steps

1. Clone this repository.
2. Open the repository in VS Code.
3. Move into the API project folder:

```bash
cd BetApi
```

4. Restore NuGet packages:

```bash
dotnet restore
```

5. Configure settings in `BetApi/appsettings.json`:
- `ConnectionStrings:DefaultConnection`
- `JwtSettings:SecretKey`
- `JwtSettings:Issuer`
- `JwtSettings:Audience`
- `JwtSettings:ExpiryMinutes`

6. Apply migrations (see migration section).

# Instructions to run the application

Run from the `BetApi` folder:

```bash
dotnet run
```

Current local host (from `BetApi.http`):

```text
http://localhost:5045
```

Swagger UI will be available in development mode at `/swagger`.

# Instructions to create needed Migrations

Run all commands from the `BetApi` folder.

## Create a new migration

```bash
dotnet ef migrations add <MigrationName>
```

Example:

```bash
dotnet ef migrations add AddUsersTable
```

## Apply migrations to the database

```bash
dotnet ef database update
```

## Remove latest migration (only if not applied to DB)

```bash
dotnet ef migrations remove
```

# Connection String structure for MySQL Database connection

Note: The current project uses SQL Server provider (`Microsoft.EntityFrameworkCore.SqlServer`).

If you need MySQL, use this structure in `ConnectionStrings:DefaultConnection`:

```text
Server=localhost;Port=3306;Database=DevDb;User=root;Password=YourPassword;
```

To switch from SQL Server to MySQL:

1. Install a MySQL EF Core provider (commonly Pomelo):

```bash
dotnet add package Pomelo.EntityFrameworkCore.MySql
```

2. Replace `UseSqlServer(...)` with `UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))` in `Program.cs`.

# Additional external libraries/packages used

The project uses these external packages:

- `Microsoft.AspNetCore.Authentication.JwtBearer` - JWT authentication middleware.
- `Microsoft.AspNetCore.OpenApi` - OpenAPI support.
- `Microsoft.EntityFrameworkCore` - ORM functionality.
- `Microsoft.EntityFrameworkCore.Design` - Migration tooling support.
- `Microsoft.EntityFrameworkCore.SqlServer` - SQL Server provider.
- `Swashbuckle.AspNetCore` - Swagger UI and OpenAPI generation.

# Swagger Documentation

Swagger is implemented and configured in `BetApi/Program.cs` with:

- API metadata (`SwaggerDoc`)
- XML comments (`IncludeXmlComments`)
- Bearer token security definition and requirement

## Endpoint descriptions

Endpoint descriptions are provided via XML comments in controllers (for example, controller action summaries in the Developers controller).

## Example JSON requests for relevant endpoints

The same examples are also available in `BetApi/BetApi.http`.

### Register user

`POST /api/auth/register`

```json
{
	"username": "hrishav",
	"password": "password123"
}
```

### Login user

`POST /api/auth/login`

```json
{
	"username": "hrishav",
	"password": "password123"
}
```

### Create developer

`POST /api/dev`

```json
{
	"firstname": "Alice",
	"lastname": "Brown",
	"roleId": 1,
	"teamId": 1
}
```

### Create project

`POST /api/project`

```json
{
	"name": "School Portal",
	"projectTypeId": 1,
	"teamId": 2
}
```

### Create team

`POST /api/team`

```json
{
	"name": "Team Alpha"
}
```

### Create project type

`POST /api/projecttype`

```json
{
	"name": "Mobile App"
}
```

### Create role

`POST /api/roles`

```json
{
	"name": "UX Designer"
}
```

## Using bearer token in Swagger

1. Call `POST /api/auth/login` and copy the token.
2. Open Swagger UI and click **Authorize**.
3. Paste the JWT token and authorize.
4. Call protected endpoints such as `/api/dev` or `/api/project` soon.
