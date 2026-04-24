# StockTracker Product API
ASP.NET Core Web API with Entity Framework Core and SQL Server.

## Setup
1. Open `ProductAPI.csproj` in Visual Studio
2. Update `appsettings.json` with your SQL Server connection string
3. Open **Package Manager Console** and run:
```
Update-Database
```
4. Press `F5` — Swagger opens automatically

## Models
| Model    | Description                        |
|----------|------------------------------------|
| Product  | Belongs to a Category and Supplier |
| Category | Has many Products                  |
| Supplier | Has many Products                  |
| Customer | Independent model                  |

## Endpoints
| Method | Route               | Action        |
|--------|---------------------|---------------|
| GET    | /api/products       | Get all       |
| GET    | /api/products/{id}  | Get by ID     |
| POST   | /api/products       | Create        |
| PUT    | /api/products/{id}  | Update        |
| DELETE | /api/products/{id}  | Delete        |

Same pattern applies for `/api/categories`, `/api/suppliers`, `/api/customers`
