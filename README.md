# Blog REST API

A REST API for a simple blog, built with **ASP.NET Core** and **SQL Server**. Users write posts; clients can list, search, create, edit and delete them. All data access goes through T-SQL stored procedures called with **Dapper**, and every request is protected by an API key.

Originally built in 2020 on .NET Core 3.1; upgraded to **.NET 8** in 2026.

## Tech stack

| Layer | Technology |
| --- | --- |
| API | ASP.NET Core 8 Web API (C#) |
| Data access | Dapper + Microsoft.Data.SqlClient, repository pattern |
| Database | SQL Server, defined as an SSDT database project (tables + stored procedures) |
| Security | Custom API-key middleware with constant-time key comparison |
| Validation | Data annotations; invalid input returns `400` with details |

## Endpoints

Every request must send the header `ApiKey: <your key>`; otherwise the API answers `401`.

| Method | Route | What it does | Success |
| --- | --- | --- | --- |
| GET | `/api/posts` | List all posts, oldest first | 200 |
| GET | `/api/posts?search=term` | Posts whose title contains `term` (wildcards are escaped) | 200 |
| GET | `/api/posts/{postId}` | One post | 200 / 404 |
| POST | `/api/posts` | Create a post for an existing user | 201 / 400 |
| PATCH | `/api/posts/{postId}` | Change the title and/or content; empty fields keep their value | 200 / 404 |
| DELETE | `/api/posts/{postId}` | Delete a post | 204 / 404 |
| GET | `/api/users` | List users | 200 |
| GET | `/api/users/{userId}` | One user | 200 / 404 |
| POST | `/api/users` | Create a user | 201 / 409 |
| PATCH | `/api/users/{userId}` | Rename a user | 200 / 404 |
| DELETE | `/api/users/{userId}` | Delete a user and their posts (one transaction) | 204 / 404 |

Example:

```bash
curl -X POST https://localhost:5001/api/posts \
  -H "ApiKey: dev-key-123" -H "Content-Type: application/json" \
  -d '{"title":"Hello","content":"My first post","userId":"phuong"}'
```

## Project structure

```
BlogAPI/
  Controllers/    PostsController, UsersController
  Data/           IPostRepo / PostRepo, IUserRepo / UserRepo (Dapper)
  Middleware/     ApiKeyMiddleware
  Models/         request and response models per resource
Blog.Database/
  dbo/Tables/             Phuong_User, Phuong_Posts (foreign key from posts to users)
  dbo/StoredProcedures/   Post_* and User_* procedures
```

## Run it locally

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download) and SQL Server (Express or LocalDB is fine).

1. **Create the database.** Open `BlogProject.sln` in Visual Studio and publish the `Blog.Database` project to a database named `BlogDb`, or run the `.sql` files in `Blog.Database/dbo` (tables first, then stored procedures).
2. **Point the API at it.** The default connection string in `BlogAPI/appsettings.json` uses `localhost` with Windows authentication. Override it if yours differs:
   ```bash
   setx ConnectionStrings__DefaultConnection "Server=(localdb)\MSSQLLocalDB;Database=BlogDb;Trusted_Connection=True;"
   ```
3. **Choose an API key.** The key is intentionally empty in source control. Set it as an environment variable:
   ```bash
   setx ApiKey "dev-key-123"
   ```
4. **Run:**
   ```bash
   cd BlogAPI
   dotnet run
   ```
   The API listens on `https://localhost:5001`.

## Design notes

- **Stored procedures only.** The API never builds SQL strings; Dapper passes parameters to procedures, which rules out SQL injection.
- **Thin controllers.** Controllers handle HTTP concerns (status codes, validation); repositories own data access.
- **Secrets stay out of the repo.** Connection strings and the API key come from configuration (environment variables or user secrets), never from committed files.
