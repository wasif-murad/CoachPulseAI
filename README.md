# CoachPulse AI — updated project

ASP.NET Core MVC / .NET 8 coaching-centre management system with a deterministic, database-grounded assistant and hosted payment checkout integration.

## Included modules

- Dashboard
- Student, teacher and batch management
- Fee records and online checkout entry point
- Attendance and exam results
- AI query page and floating assistant
- SQLite local database or PostgreSQL through Entity Framework Core
- Responsive desktop/tablet/mobile layout

## Run locally

1. Install the **.NET 8 SDK** (the project targets `net8.0`).
2. Extract the ZIP and open `CoachPulseAI.sln` in Visual Studio 2022 or later.
3. Restore packages and run the project. The default connection uses local SQLite (`coachpulse.db`).
4. For PostgreSQL, set `ConnectionStrings:DefaultConnection` to a PostgreSQL connection string, for example through the environment variable `ConnectionStrings__DefaultConnection`.
5. Use HTTPS when testing login and payment callbacks.

In Development, the application seeds demo accounts when the database is empty:

- `admin@coachpulse.com` / `admin123`
- `staff@coachpulse.com` / `staff123`

For a first production startup, set `COACHPULSE_ADMIN_PASSWORD` and `COACHPULSE_STAFF_PASSWORD` to strong unique values. Production seeding refuses to create default demo accounts when these values are missing. Existing demo accounts in an already-created database must still be replaced before deployment. Passwords are PBKDF2-SHA256 hashed with per-password random salts; existing legacy hashes are upgraded after a successful login. Passwords are now PBKDF2-SHA256 hashed with per-password random salts; existing legacy hashes are upgraded after a successful login.

## AI agent behaviour

The agent uses deterministic EF Core queries against current database records. It does not send a full student/teacher/payment database snapshot to an external LLM. It recognizes the supported domains (student records, fee balances, attendance, exam results, batches and teachers), returns only the relevant result, limits question length, logs each user's own history, and gives a useful fallback when a query is unsupported or records are absent. This design prioritizes grounded answers over free-form generation. Add new query intents as separate methods in `Services/CoachingAiAgentService.cs` and test them against empty and populated databases.

## bKash / Nagad / card payments

The project includes a **hosted SSLCommerz checkout adapter**. SSLCommerz can expose bKash, Nagad and card methods according to the merchant account's enabled channels. The application never collects or stores card numbers, CVV or PINs. It records a pending transaction, redirects to the provider's hosted page, and updates a fee only after server-to-server validation confirms transaction ID, BDT currency and amount. Duplicate callbacks are guarded by an atomic pending-to-paid transition.

Configure credentials using environment variables (do not commit secrets):

```powershell
$env:SSLCommerz__StoreId = "YOUR_MERCHANT_STORE_ID"
$env:SSLCommerz__StorePassword = "YOUR_MERCHANT_STORE_PASSWORD"
$env:SSLCommerz__IsSandbox = "true"
$env:Payments__PublicBaseUrl = "https://your-public-https-domain.example"
$env:COACHPULSE_ADMIN_PASSWORD = "Use-a-long-unique-secret-here"
$env:COACHPULSE_STAFF_PASSWORD = "Use-another-long-unique-secret-here"
```

For production, set `SSLCommerz__IsSandbox=false`, use the merchant's live credentials, set `Payments__PublicBaseUrl` to the exact public HTTPS origin, and register the public HTTPS callback URLs with the provider. The merchant account must have bKash, Nagad and card channels enabled. Test success, failure, cancel, duplicate callback, mismatched amount, and delayed IPN scenarios in sandbox before going live. Do not enable live checkout until the merchant credentials and callback domain are verified.

## Security and deployment checklist

- Use a supported .NET 8 patch runtime and keep NuGet packages updated.
- Set a strong PostgreSQL password and restrict database network access.
- Use HTTPS behind a correctly configured reverse proxy; configure forwarded headers before deployment if TLS terminates at a proxy.
- Replace demo accounts and add an administrator password-change workflow before production.
- Store secrets in environment variables or a secret manager, never in source control.
- Configure backups, monitoring, log retention, and restore testing.
- Review role permissions for every business operation before granting staff accounts.
- Apply database migrations through a controlled deployment process when changing the schema.
- Obtain and follow the payment provider's merchant, compliance, refund and reconciliation requirements.

## Important limitation

No software can honestly be certified as “100% secure”, “bug-free”, or “100% accurate” solely from source-code changes. This archive has not been compiled or run in this environment because the .NET SDK is not installed here. Run `dotnet restore`, `dotnet build`, and end-to-end tests in your development environment before relying on it. A production release also requires real merchant credentials, HTTPS/domain configuration, security review, and testing with your actual database and roles.
