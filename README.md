# Personal Finance / Expense Tracker

A small full-stack app: an ASP.NET Core REST API backend (C#, EF Core,
SQLite) with a minimal HTML/JS frontend. CRUD for expenses, categories,
and basic reporting (totals by category and by month).

## Stack
- **Backend**: ASP.NET Core 8 Web API, EF Core, SQLite
- **Frontend**: single-file HTML + vanilla JS (no build step)

## Project structure
```
backend/ExpenseTracker.Api/
  Models/          # Expense, Category
  Data/            # AppDbContext (EF Core, seeds default categories)
  DTOs/            # request/response shapes
  Controllers/     # ExpensesController, CategoriesController
  Program.cs       # app setup, CORS, auto-creates the SQLite DB on startup
frontend/
  index.html       # calls the API directly, no build tooling needed
```

## Run the backend

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
cd backend/ExpenseTracker.Api
dotnet restore
dotnet run
```

On first run it creates `expenses.db` (SQLite) in that folder and
seeds 5 default categories (Food, Transport, Housing, Entertainment,
Other). The API runs at `http://localhost:5279` by default, with
Swagger UI at `http://localhost:5279/swagger` for exploring/testing
endpoints directly.

## Run the frontend

Just open `frontend/index.html` in a browser — it calls the API at
`http://localhost:5279/api`. No server or build step needed.

(If your backend runs on a different port, update `API_BASE` at the
top of the `<script>` block in `index.html`.)

## API endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/categories` | List all categories |
| GET | `/api/expenses` | List expenses (filters: `categoryId`, `from`, `to`) |
| GET | `/api/expenses/{id}` | Get one expense |
| POST | `/api/expenses` | Create an expense |
| PUT | `/api/expenses/{id}` | Update an expense |
| DELETE | `/api/expenses/{id}` | Delete an expense |
| GET | `/api/expenses/summary/by-category` | Totals grouped by category |
| GET | `/api/expenses/summary/by-month` | Totals grouped by month |

### Example: create an expense
```bash
curl -X POST http://localhost:5279/api/expenses \
  -H "Content-Type: application/json" \
  -d '{"description":"Groceries","amount":42.50,"date":"2026-07-20","categoryId":1}'
```

## Notes
- No authentication in this version — it's intentionally kept simple
  for CRUD/reporting practice. Adding JWT-based auth (register/login,
  `[Authorize]` on controllers, a `User` foreign key on `Expense`)
  would be a natural next step.
- SQLite was chosen over SQL Server so the project runs with zero
  external setup — swap the `UseSqlite(...)` call in `Program.cs` for
  `UseSqlServer(...)` if you want to point it at SQL Server instead.
- The database is created via `EnsureCreated()` rather than EF Core
  migrations, to keep the project runnable with a single `dotnet run`.
  For a production app, switch to `dotnet ef migrations add InitialCreate`
  and `Database.Migrate()`.

## License
MIT
