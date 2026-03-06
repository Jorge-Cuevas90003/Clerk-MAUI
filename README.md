# AuthDemo: Clerk + MAUI + .NET 8 Web API

Complete example of federated identity architecture (Passwordless OTP).

## Architecture

1. **Frontend (MAUI):** Native login intercepting OAuth with `Microsoft.Identity.Client` and `WebAuthenticator`.
2. **Backend (.NET 8):** Validates user existence against a local database.
3. **Clerk:** Identity provider that handles OTP code delivery and validation.

## How to Run Locally

1. Clone the repository.
2. Copy something like `{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=local_auth.db"
  },
  "Clerk": {
    "Domain": "YOUR_CLERK_DOMAIN.clerk.accounts.dev",
    "SecretKey": "sk_test_xxxxxx"
  }
}` and rename it to `appsettings.json`. Set up your Clerk credentials.
3. Run the Python script in `/src/migration/` to create the test SQLite database.
4. Run the Web API.
5. Run the MAUI application.
