# GitHub Repository Explorer

Search GitHub repositories and save bookmarks with Angular Material and a
.NET API. Users authenticate with JWT; complete repository objects are kept in
a custom in-memory session per user. Bookmarks are lost when the API restarts.

## Prerequisites

- .NET 10 SDK.
- Node.js 24.15 or later in the Node 24 series, Node.js 22.22.3 or later in
  the Node 22 series, or Node.js 26 or later.
- npm and internet access for package installation and GitHub searches.

## Run the backend

From the repository root in PowerShell:

```powershell
dotnet run --project backend\GitHubExplorer.Api\GitHubExplorer.Api.csproj
```

The launch profile uses Development and listens at `http://localhost:5071`.
If no JWT signing key is configured in Development, the API logs a warning and
uses a public, predictable development-only key. A configured key takes
precedence. This fallback is insecure and must never be used for a deployed
environment.

For non-Development environments, supply a securely generated, unique
`Jwt:SigningKey` through an environment variable or secret provider; startup
fails without one. The key must contain at least 32 UTF-8 bytes. For example,
to run Production locally without the Development launch profile:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Production'
$env:Jwt__SigningKey = [System.Net.NetworkCredential]::new('', (Read-Host 'JWT signing key' -AsSecureString)).Password
dotnet run --project backend\GitHubExplorer.Api\GitHubExplorer.Api.csproj --no-launch-profile
```

Never commit real signing keys.

## Run the frontend

In another PowerShell terminal, from the repository root:

```powershell
Set-Location frontend\github-explorer
npm ci
npm start
```

Open `http://localhost:4200`. The API base URL is configured in
`frontend\github-explorer\src\environments\environment.ts`. The backend's
default CORS configuration allows `http://localhost:4200`.

After signing in, search for repositories using Enter or the Search button.
Cards show available descriptions, star and fork counts, and language. Use a
result card's Bookmark button to save it. Open Bookmarks in the navigation to
view and remove saved repositories. View opens a repository on GitHub in a new
tab.

## Demo users

These are public demonstration credentials, not production accounts. The API
stores salted password hashes, not plaintext passwords.

| Username | Password |
|---|---|
| `chaim` | `Demo123!` |
| `tamir` | `Demo456!` |
| `guest` | `Demo789!` |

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
