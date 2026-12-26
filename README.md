# Mini Store
Simple full-stack course project: product CRUD, in-memory cart and checkout. No authentication or payments.

## Technologies
.NET 10, ASP.NET Core Controllers, EF Core 10, PostgreSQL, Angular 20 standalone, TypeScript, plain CSS.

## Database and backend
Install .NET 10 SDK and PostgreSQL. Create a database named `mini_store` (or let EF create it if your account can create databases). Configure your own PostgreSQL credentials locally with user secrets (never commit passwords):
```sh
cd MiniStore.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=mini_store;Username=postgres;Password=YOUR_LOCAL_PASSWORD"
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet restore
dotnet ef database update -- --environment Development
dotnet run --urls http://localhost:5000 --environment Development
```
If dotnet-ef is installed already, use `dotnet tool update --global dotnet-ef --version 10.0.0`. OpenAPI JSON: http://localhost:5000/openapi/v1.json. The initial migration creates the three tables and five sample products. Product prices are calculated on the server during checkout; product deletion is blocked when referenced by an order.

## Angular
Install Node.js 22 (22.12 or newer). Open a separate terminal:
```sh
cd mini-store-client
npm install
npm start
```
Visit http://localhost:4200. Add/edit/delete products, add products to cart, change quantity, remove products and submit checkout. Cart is intentionally in memory.

## QA
Import `QA/MiniStore.postman_collection.json` into Postman. Follow `QA/QA-Report.md`, record actual outcomes after running the app, and save real screenshots in `QA/screenshots/`. No runtime tests were executed in the generation environment. The supplied migration and snapshot are hand-authored. PendingModelChangesWarning is suppressed for this initial migration; verify the actual schema and regenerate a snapshot with EF tooling before evolving the model.
