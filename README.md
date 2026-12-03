# SimpleShoppingCart

An ASP.NET Core 9 MVC web shop: users sign up and sign in, browse products by supplier, and an admin area manages the catalogue. Data lives in SQL Server through EF Core.

## What it does

- Registration and sign-in with cookie authentication (8-hour sliding session).
- Passwords are hashed with PBKDF2-SHA256 (210,000 iterations, per-user salt). Legacy plaintext passwords are re-hashed on the next successful sign-in.
- Product catalogue with vendor companies, a bought-products table and an admin page.
- EF Core migrations for the whole schema, including the widened password column.

## Tech stack

- ASP.NET Core 9 MVC with Razor views
- Entity Framework Core 9 + SQL Server
- Cookie authentication
- xUnit tests with EF Core InMemory

## Project layout

```
SimpleShoppingCart/
  SimpleShoppingCart/          MVC app
    Controllers/               Auth, ShopCart, Admin
    Helpers/                   DBWorker, Validate, PasswordHasher
    Models/, Data/, Migrations/, Views/
  SimpleShoppingCart.Tests/    xUnit tests
```

## Getting started

Prerequisites: [.NET 9 SDK](https://dotnet.microsoft.com/download), SQL Server (LocalDB or a full instance) and the EF Core CLI (`dotnet tool install --global dotnet-ef`).

The default connection string in `appsettings.json` points to `localhost`, database `ShoppingCartDb`, with Windows authentication. To use another server, override it with user secrets:

```bash
cd SimpleShoppingCart/SimpleShoppingCart
dotnet user-secrets set "ConnectionStrings:SimpleShoppingCartContext" "<your connection string>"
dotnet ef database update
dotnet run
```

## Tests

```bash
cd SimpleShoppingCart
dotnet test
```

The suite has 24 tests covering `PasswordHasher`, `DBWorker` and `Validate`. EF Core InMemory is case-sensitive, unlike a default SQL Server collation, so a few lookups behave slightly differently from production.

## Trade-offs and known limitations

- **No end-to-end tests.** Controllers and views are not covered; the tests stop at the helper layer.
- **Basic input validation.** `Validate` checks the sign-up and sign-in fields, but there are no rate limits or lockout after failed sign-ins.
- **A `Dockerfile` exists but there is no Docker Compose and no CI.** The database has to be provided separately.
- **Cart and checkout are early-stage.** The data model has a bought-products table, but the purchase flow is minimal.

## What I would do for production

- Add account lockout and rate limiting on sign-in, plus anti-forgery checks on every POST.
- Add Docker Compose with SQL Server and a GitHub Actions workflow that builds and runs the tests.
- Cover the controllers with integration tests (`WebApplicationFactory`).
- Move secrets out of configuration files and into a secret store.
