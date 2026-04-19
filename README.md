# SafeVault

SafeVault is a simple ASP.NET Core Web API that shows basic authentication, role-based authorization, input validation, and secure in-memory storage.

## Sample Accounts

- Admin: `admin` / `Admin123!`
- User: `alice` / `User123!`

## Endpoints

- `POST /api/auth/login`
- `GET /api/users` - admin only
- `GET /api/users/me` - authenticated user
- `GET /api/users/{id}` - admin or the matching user

## Security Notes

- No SQL database is used, so SQL injection is eliminated by design in this sample.
- Username input is trimmed and restricted to a safe character set, which blocks stored XSS-style payloads before they reach the data layer.
- Passwords are hashed with ASP.NET Core's built-in password hasher.
- Passwords are never serialized back to clients because the model ignores the `Password` field.
- Model validation rejects empty usernames, unsafe username characters, passwords shorter than 6 characters, and passwords without at least one letter and one number.
- JWT configuration is validated at startup, including a minimum signing-key length.

## Tests

The test project includes integration tests for:

- Invalid login input
- Anonymous access blocked
- Normal users blocked from the admin list
- Admin access to all users
- Normal users limited to their own data

## Sample Security Requests

```bash
# Invalid username
curl -X POST http://localhost:5099/api/auth/login ^
	-H "Content-Type: application/json" ^
	-d "{\"username\":\"\",\"password\":\"User123!\"}"

# Weak password
curl -X POST http://localhost:5099/api/auth/login ^
	-H "Content-Type: application/json" ^
	-d "{\"username\":\"alice\",\"password\":\"123\"}"

# SQL injection style input
curl -X POST http://localhost:5099/api/auth/login ^
	-H "Content-Type: application/json" ^
	-d "{\"username\":\"admin' OR '1'='1\",\"password\":\"User123!\"}"

# Admin access test
curl http://localhost:5099/api/users ^
	-H "Authorization: Bearer <admin-token>"
```

## Run

Install the .NET 8 SDK, then run:

```bash
dotnet test tests/SafeVault.Tests/SafeVault.Tests.csproj
dotnet run --project src/SafeVault.Api/SafeVault.Api.csproj
```