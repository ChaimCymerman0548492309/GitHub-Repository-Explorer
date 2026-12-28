# GitHub Repository Explorer

Search GitHub repositories, bookmark results, and manage bookmarks with a
separate in-memory session for each demo user.

## Architecture

- **Frontend:** Angular 22 standalone components, Angular Material, RxJS,
  HttpClient, and Angular Router.
- **Backend:** .NET 10 ASP.NET Core Web API. The backend calls GitHub's
  repository search API and preserves complete repository JSON objects.
- **Authentication:** predefined demo users and signed JWT bearer tokens.
- **Storage:** a custom, thread-safe in-memory bookmark service; no database,
  Redis, or ASP.NET Core Session.

The Angular application is in `frontend\github-explorer`; the API is in
`backend\GitHubExplorer.Api`. Development prompts are in `docs\prompts.md`.

## Prerequisites

- .NET 10 SDK.
- Node.js 24.15 or later in the Node 24 series, Node.js 22.22.3 or later in
  the Node 22 series, or Node.js 26 or later.
- npm and internet access for package installation and GitHub searches.

## Backend configuration and startup

In Development the backend runs immediately, with no setup: from the repository
root in PowerShell:

```powershell
dotnet run --project backend\GitHubExplorer.Api\GitHubExplorer.Api.csproj
```

`dotnet run` uses the project's launch profile, which sets
`ASPNETCORE_ENVIRONMENT=Development`. If no valid `Jwt:SigningKey` is configured,
Development falls back to a clearly marked development-only signing key in
`Program.cs`, so no user-secrets step is needed to try the project. That fallback
value is public and well known — it is not a secret and must never protect a real
deployment. (If you start the API without the launch profile, set
`ASPNETCORE_ENVIRONMENT=Development` yourself to get the same behavior.)

The Development API listens at `http://localhost:5071`; Swagger is available at
`http://localhost:5071/swagger`. Non-secret defaults are in
`backend\GitHubExplorer.Api\appsettings.json`, with an example in
`backend\GitHubExplorer.Api\appsettings.example.json`.

For any environment other than Development, a real signing key is required: the
API refuses to start without one. Provide `Jwt:SigningKey` outside source
control — for example through the `Jwt__SigningKey` environment variable, .NET
user secrets, or a secret provider. The key must contain at least 32 UTF-8
bytes. To generate one and store it in user secrets from PowerShell:

```powershell
$project = 'backend\GitHubExplorer.Api\GitHubExplorer.Api.csproj'
$keyBytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($keyBytes) } finally { $rng.Dispose() }
dotnet user-secrets set 'Jwt:SigningKey' ([Convert]::ToBase64String($keyBytes)) --project $project
```

A configured key is used in Development too, so setting one overrides the
fallback. Configure issuer, audience, expiration, and allowed CORS origins as
needed. Never commit signing keys.

## Frontend startup

In another PowerShell terminal, from the repository root:

```powershell
Set-Location frontend\github-explorer
npm ci
npm start
```

Open `http://localhost:4200`. The API base URL is configured in
`frontend\github-explorer\src\environments\environment.ts`. The backend's
default CORS configuration allows `http://localhost:4200`.

## Demo users

These are public demonstration credentials, not production accounts. The API
stores salted password hashes, not plaintext passwords.

| Username | Password |
|---|---|
| `chaim` | `Demo123!` |
| `tamir` | `Demo456!` |
| `guest` | `Demo789!` |

There is no registration or database. Replace the demo authentication design
and use HTTPS and appropriate secret management for any real deployment.

## Authentication and bookmarks

After login, Angular keeps the JWT in `sessionStorage` and attaches it only to
requests for the configured backend API. Route guards redirect unauthenticated
users to login; the API independently validates the signature, issuer, audience,
expiry, and user ID. Logout removes the token from the browser session.

Bookmarks are stored only in backend memory, keyed by the user ID from validated
JWT claims and the GitHub repository ID. The complete repository object is
preserved, including fields not displayed in the UI. Duplicate bookmarks are
prevented. Bookmarks persist across logout and login for the same user while the
backend process is running, but are lost when it restarts. Memory is not shared
between backend instances.

## API endpoints

| Method and endpoint | Description |
|---|---|
| `POST /api/auth/login` | Authenticate a demo user and return a JWT and user details. |
| `GET /api/repositories/search?q=...` | Search GitHub through the backend. |
| `GET /api/bookmarks` | Get the authenticated user's bookmarks. |
| `POST /api/bookmarks` | Save a complete repository object; returns 201 when added or 204 for a duplicate. |
| `DELETE /api/bookmarks/{id}` | Remove the user's bookmark; returns 204 or 404 if absent. |

Search and bookmark endpoints require a valid bearer token. Empty searches and
invalid bookmark input return 400; upstream GitHub failures and rate limits are
surfaced as API errors.

## Build

From the repository root:

```powershell
dotnet build backend\GitHubExplorer.Api\GitHubExplorer.Api.csproj
Set-Location frontend\github-explorer
npm run build
```
