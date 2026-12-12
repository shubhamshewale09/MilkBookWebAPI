# MilkBook

ASP.NET Core Web API following the AlphaTech 4-layer pattern.

| Project | Layer |
|---|---|
| `MilkBookAPI` | API: controllers, `[Authorize]` attribute, JWT middleware, `Program.cs` (DI) |
| `DAL` | Data access: `*DAL` classes + `Interface/I*DAL`, `SQLDBContext`, exception handling |
| `Model` | Request/response models, `QueryResponseModel`, DataTable converters |
| `MilkBookAPIDb` | SQL project: tables, table types, stored procedures, seed data |

Pattern for every new module `X`: `Model/X/*`, `DAL/X/Interface/IXDAL.cs` + `DAL/X/XDAL.cs`,
`MilkBookAPI/Controllers/X/XController.cs`, stored procedures in `StoredProcedure.sql`,
register `IXDAL` in `Program.cs`, add the module + actions to `DefaultInsertScript.sql`.

## Setup
1. Create database `DB_MilkBook` and run, in order: `Table.sql`, `TableTypes.sql`, `StoredProcedure.sql`, `DefaultInsertScript.sql`.
2. Connection string: `MilkBookAPI/appsettings.json` -> `ConnectionStrings:DefaultConnection`.
3. JWT secret (not stored in git):
   `dotnet user-secrets set "AppSettings:Secret" "<long random string>" --project MilkBookAPI`
4. Run `MilkBookAPI`, open `/swagger`.

Seeded login: mobile `9999999999`, password `ChangeMe@123` (Super Admin). Change it after setup.

## Auth
- `POST api/Login/AdminLogin` (Super Admin / Admin), `POST api/Login/StaffLogin` (Manager / Staff) -> returns a JWT.
- Send `Authorization: Bearer <token>`. `[Authorize]` = any logged-in user, `[Authorize(RoleTypeIds.SuperAdmin, RoleTypeIds.Admin)]` = specific roles.
