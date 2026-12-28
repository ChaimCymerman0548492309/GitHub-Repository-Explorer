# AI Development Prompts

## Project information

The initial user-provided attachment was titled "GITHUB REPOSITORY EXPLORER
Complete Full Stack Home Assignment Specification". It contained the overall
requirements and the phase prompts below. Only phases actually undertaken are
recorded here.

## Phase 1 - Architecture

The attachment included this prompt:

> Act as a Senior Full Stack Software Architect.
>
> Analyze the complete project requirements.
>
> Before writing application code, produce:
>
> 1. Architecture overview.
> 2. Frontend/backend responsibilities.
> 3. API endpoints.
> 4. Data models.
> 5. Authentication flow.
> 6. Custom Session design.
> 7. Security considerations.
> 8. Folder structure.
> 9. Implementation plan.
> The architecture must follow the file structure defined in this specification.
>
> Keep it simple.
>
> Do not introduce a database.
>
> Do not use built-in ASP.NET Session.
>
> Do not generate application code yet.
>
> Wait for approval.

Progress: the architecture was proposed without application code. The user
subsequently approved it.

## Phase 2 - Backend Project Setup

The attachment included this prompt:

> Act as a Senior .NET 10 Developer.
>
> Create the backend foundation.
>
> Requirements:
>
> 1. Create ASP.NET Core Web API using .NET 10.
> 2. Configure dependency injection.
> 3. Configure CORS for Angular.
> 4. Configure Swagger/OpenAPI.
> 5. Configure JWT Bearer Authentication infrastructure.
> 6. Configure HttpClient.
> 7. Configure centralized exception handling.
> 8. Configure JSON serialization.
> 9. Use async/await.
> Use the approved folder structure.
>
> Do not create unnecessary folders.
>
> Keep Program.cs readable.
>
> Verify that the project builds.
>
> Explain each created file.

The actual follow-up prompt was:

> Architecture approved.
>
> Proceed to Phase 2 – Backend Project Setup.
>
> Before implementation:
>
> 1. Verify that .NET 10 SDK is available.
> 2. Create the backend project using the approved folder structure.
> 3. Keep the implementation simple and readable.
> 4. Do not introduce additional architectural layers.
> 5. Configure dependency injection, CORS, Swagger and centralized error handling.
> 6. Prepare JWT authentication infrastructure without implementing the full authentication flow yet.
> 7. Configure HttpClient for the upcoming GitHub integration.
> 8. Add appropriate configuration examples without committing secrets.
> After implementation:
>
> - List all created files.
> - Explain each file briefly.
> - Run dotnet build.
> - Fix all compilation errors.
> - Report the actual build result.
> Do not start the Angular implementation yet.
>
> Update docs/prompts.md with the actual prompt used and the development progress.

Progress: the .NET 10 API foundation and configuration examples were created.
The installed system .NET host had no SDK, so SDK 10.0.405 was installed in the
session workspace for development. The backend build succeeded with zero
warnings and errors. Smoke tests verified that a missing signing key prevents
startup, the development Swagger document and UI respond, and CORS accepts the
configured Angular origin but does not allow an unapproved origin. A NuGet
vulnerability check reported no vulnerable packages at the time of the check.
No application endpoints, login flow, GitHub integration, bookmarks, or Angular
frontend have been implemented yet.

## Phase 3 - GitHub API Integration

The attachment included this prompt:

> Implement GitHub repository search.
>
> External API:
>
> GET [https://api.github.com/search/repositories?q={searchKeyword}](https://api.github.com/search/repositories?q={searchKeyword})
>
> Backend endpoint:
>
> GET /api/repositories/search?q={searchKeyword}
>
> Requirements:
>
> 1. The frontend must never call GitHub directly.
> 2. Backend must call GitHub using HttpClient.
> 3. Encode search keywords safely.
> 4. Set a valid GitHub User-Agent header.
> 5. Deserialize GitHub responses.
> 6. Handle empty search queries.
> 7. Handle GitHub errors.
> 8. Handle rate limits.
> 9. Handle network failures.
> 10. Handle timeouts.
> Repository information includes:
>
> - id
> - name
> - full_name
> - description
> - html_url
> - stargazers_count
> - language
> - owner.login
> - owner.avatar_url
>
> ### Important: Complete Repository Object
> The assignment explicitly requires storing the entire repository result.
>
> Do not create a reduced model containing only selected properties.
>
> Preserve the complete GitHub repository JSON object, including additional properties not currently displayed by the frontend.
>
> Use an appropriate approach such as JsonElement or a complete strongly typed model with an extension-data mechanism.
>
> The stored bookmark must be sufficient to reproduce the original repository result.
>
> Implement:
>
> - GitHubRepository model.
> - GitHubOwner model.
> - GitHubService.
> - RepositoriesController.
> Verify the search endpoint.

The actual follow-up prompt was:

> Phase 2 approved.
>
> Proceed to Phase 3 – GitHub API Integration.
>
> Requirements:
>
> 1. Implement GitHubService using the configured HttpClient.
> 2. Call GitHub's repository search API exclusively from the backend.
> 3. Support keyword search and URL encoding.
> 4. Set the required GitHub API headers, including User-Agent and Accept.
> 5. Create typed models for the repository search response, repository, and owner.
> 6. Preserve the complete GitHub repository JSON, including fields not explicitly modeled.
> 7. Use `long` for GitHub repository IDs.
> 8. Handle empty queries, rate limits, timeouts, and GitHub API errors with clear responses.
> 9. Do not implement authentication, bookmarks, or Angular yet.
> 10. Keep the code simple and consistent with the approved architecture.
> After implementation:
>
> - List created or modified files.
> - Explain the implementation briefly.
> - Run `dotnet build` and fix errors.
> - Test a real GitHub search if network access permits.
> - Show the actual response structure and test results.
> - Update `docs/prompts.md` with the exact prompt used and actual progress.
> Do not proceed to Phase 4 without reporting the results.

Progress: the backend search endpoint, GitHub client, and typed models were
implemented. JSON extension data preserves additional repository and owner
fields. The backend build succeeded with zero warnings and errors, and all 16
focused tests passed. These tests cover encoding, preservation, error mapping,
timeouts, cancellation, and query validation. A real backend search for
`repo:angular/angular` returned HTTP 200 and one matching repository; the
returned repository included 82 fields and its owner included 19 fields.
Missing and whitespace queries returned HTTP 400 in a live API check. A NuGet
vulnerability check reported no vulnerable packages at the time of the check.
Login, bookmarks, and Angular remain unimplemented.

## Phase 4 - Authentication and JWT

The actual follow-up prompt was:

> Proceed to Phase 4 – Authentication and JWT.
>
> Important project rule:
> Do NOT create test projects, unit tests, integration tests, or automated test suites. Do not spend time on automated testing. Verify only with dotnet build and essential manual checks.
>
> Implement only the assignment requirements:
>
> 1. Implement login with predefined demo users.
> 2. Store passwords as secure hashes, never plaintext.
> 3. Generate a signed JWT for each successful login.
> 4. Include a unique user ID in the JWT claims.
> 5. Configure JWT validation middleware.
> 6. Return the token and basic user information to Angular.
> 7. Keep the implementation simple. No database, registration, refresh tokens, or unnecessary infrastructure.
> 8. Store signing secrets outside source control.
> 9. Do not implement Angular or bookmarks yet.
> After implementation:
>
> - Run dotnet build and fix compilation errors.
> - Perform only a basic manual login check if practical.
> - List modified and created files.
> - Update docs/prompts.md with the actual prompt and progress.
> - Do not create or run tests.
> - Stop after Phase 4 and report the result.

Progress: login for the three predefined users, salted password-hash
verification, and signed JWT issuance were implemented. JWT signature, issuer,
audience, and lifetime validation were already configured and remain enabled.
The backend build succeeded with zero warnings and errors. Basic manual requests
returned HTTP 200 for each demo user, with the corresponding user ID in the JWT
subject, and HTTP 401 for an invalid password. No protected application endpoint
exists yet, so token enforcement on such an endpoint was not checked. No tests
were created or run in this phase. Bookmarks and Angular remain unimplemented.

## Phase 5 - Custom Session Storage

The actual follow-up prompt was:

> Proceed to Phase 5 – Custom Session Storage.
>
> Focus strictly on the home assignment requirements.
>
> 1. Implement CustomSessionService using ConcurrentDictionary.
> 2. Store bookmarks separately for each authenticated user.
> 3. Use the authenticated User ID from JWT claims as the outer key.
> 4. Use GitHub repository ID (long) as the inner key.
> 5. Store the complete GitHubRepository object, including additional JSON fields.
> 6. Support adding, retrieving and removing bookmarks.
> 7. Prevent duplicate bookmarks.
> 8. Ensure one user's bookmarks are never visible to another user.
> 9. Keep data in memory only. No database, Redis or ASP.NET Core Session.
> 10. Keep the implementation simple and readable.
> Do not create or run automated tests or test projects. Do not add unnecessary infrastructure.
>
> After implementation:
>
> - Run dotnet build.
> - Fix compilation errors.
> - Perform only essential manual verification if practical.
> - List changed files and summarize the result.
> - Update docs/prompts.md with the actual prompt and progress.
> - Stop after Phase 5. Do not start Angular.

Progress: a singleton in-memory bookmark service was added, using an
authenticated principal's user ID and the repository ID as dictionary keys.
It supports add, retrieve, and remove, rejects duplicates, and copies
repositories and their additional JSON fields when storing and returning them.
JWT inbound claim mapping was explicitly enabled. The backend build succeeded
with zero warnings and errors. Functional bookmark and user-isolation checks
were not performed because bookmark endpoints do not exist yet; those endpoints
must require authorization and pass the validated JWT principal. No tests or test
projects were created or run in this phase. Angular remains unimplemented.

## Phase 6 - Backend API Integration

The actual follow-up prompt was:

> Proceed to Phase 6 – Backend API Integration.
>
> Implement only the endpoints required by the assignment:
>
> 1. POST /api/auth/login (already implemented – keep it working).
> 2. GET /api/repositories/search?q=keyword (already implemented – keep it working).
> 3. GET /api/bookmarks – return the authenticated user's bookmarks.
> 4. POST /api/bookmarks – save the complete repository object for the authenticated user.
> 5. DELETE /api/bookmarks/{id} – remove a bookmark.
> Requirements:
>
> - Protect bookmarks endpoints with JWT authorization.
> - Extract user ID exclusively from the validated JWT claims.
> - Never accept user ID from request parameters or body.
> - Keep users' bookmarks isolated.
> - Use the existing CustomSessionService.
> - Return appropriate HTTP status codes.
> - Do not add unnecessary layers or features.
> - Do not create or run automated tests.
> - Do not start Angular yet.
> After implementation:
>
> - Run dotnet build and fix errors.
> - Perform basic manual HTTP checks for login, search, add bookmark, list bookmarks, delete bookmark and user isolation, if practical.
> - Update README.md with the actual endpoints and example requests.
> - Update docs/prompts.md with the actual prompt and progress.
> - Report the actual results and stop after Phase 6.

Progress: JWT-protected bookmark endpoints were added using the existing session
service. JWTs without a user ID are rejected, and repository IDs must be positive.
The backend build succeeded with zero warnings and errors. Manual HTTP requests
returned 200 for both users' logins and a live GitHub search, 201 for a new
bookmark, 204 for a duplicate and successful deletion, 404 for a missing
bookmark, 400 for an invalid repository ID, and 401 for missing or invalid JWTs.
The first user's bookmark was absent from the second user's initial empty list;
after each user saved the same repository, deleting the first user's bookmark
left the second user's copy intact. The saved repository retained all 82
top-level fields observed in the search result, including checked owner and
additional fields. An initial manual display wrapped empty arrays incorrectly;
the raw JSON was rechecked and confirmed to be `[]`. No automated tests were
created or run. Angular remains unimplemented.

## Phase 7 - Angular Frontend Setup

The actual follow-up prompt was:

> Proceed to Phase 7 – Angular Frontend Setup.
>
> Focus only on the home assignment.
>
> 1. Create the Angular 21+ frontend using standalone components.
> 2. Configure Angular Material.
> 3. Configure HttpClient and application routing.
> 4. Create the basic folder structure:
>
> - models
> - services
> - components
> 5. Create typed models for authentication and GitHub repositories.
> 6. Configure the backend API base URL.
> 7. Add only the basic application shell and navigation structure.
> Do not implement login, search or bookmarks screens yet.
> Do not add unnecessary libraries or architecture.
> Do not create or run automated tests.
> Do not modify the backend unless absolutely necessary.
>
> After implementation:
>
> - Verify the Angular version.
> - Run npm build and fix compilation errors.
> - List created files.
> - Update docs/prompts.md with the actual prompt and progress.
> - Stop after Phase 7.

Progress: the standalone frontend shell, Material styling, routing, HttpClient,
typed models, and backend URL configuration were added. The feature navigation
items are disabled until their screens are implemented. Angular 22.3.4, Angular
CLI 22.3.2, and Material 22.3.5 were verified using Node.js 24.24.0. Angular 21
was initially scaffolded, then updated to Angular 22, which also satisfies the
requested version range and removed the reported development-dependency
advisories. The final `npm run build` succeeded, `npm audit` reported zero
vulnerabilities, and the shell was inspected in a browser. No automated tests
were created or run, and the backend was not modified.

## Phases 7-11 - Remaining Implementation

The actual follow-up prompt was:

```text
Complete the remaining implementation of the GitHub Repository Explorer home assignment (Phases 7–11).

IMPORTANT PRIORITIES:

- Focus exclusively on satisfying the original home assignment requirements.
- Keep the implementation simple, readable and functional.
- Do not overengineer.
- Do not create or run automated tests, unit tests or integration tests.
- Do not add unnecessary dependencies or infrastructure.
- Verify compilation/build only. We will perform manual end-to-end testing separately.
- Do not rewrite working backend functionality unless required for integration.

## Phase 7 – Angular Setup

1. Create the Angular 21+ frontend using standalone components.
2. Use Angular Material.
3. Configure HttpClient, routing and application configuration.
4. Create typed models for users, authentication and GitHub repositories.
5. Create the required services and component structure.
6. Configure the backend API base URL.

## Phase 8 – Authentication

1. Implement a login screen.
2. Connect it to POST /api/auth/login.
3. Store the JWT in sessionStorage.
4. Implement an HTTP interceptor that attaches the JWT to backend API requests.
5. Do not attach the token to external requests.
6. Implement an authentication guard.
7. Redirect unauthenticated users to login.
8. Implement logout and clear the stored token.
9. Handle invalid credentials and API errors.
Use the existing backend demo users. Do not create registration or a database.

## Phase 9 – GitHub Repository Search

1. Build the main search screen.
2. Allow searching by keyword.
3. Support both Enter and search button.
4. Call GET /api/repositories/search?q=keyword.
5. Never call GitHub directly from Angular.
6. Display repository cards containing:

- Repository name
- Owner avatar
- Owner name
- Description
- Stars count
- Language
- GitHub repository link
7. Add a bookmark button to every repository.
8. Show loading, empty and error states.
9. Prevent duplicate bookmark actions or handle the backend response correctly.

## Phase 10 – Bookmarks

1. Implement a bookmarks screen.
2. Load bookmarks from GET /api/bookmarks.
3. Display saved repositories using the same repository card design.
4. Allow removing bookmarks using DELETE /api/bookmarks/{id}.
5. Update the UI after successful removal.
6. Ensure the bookmarks screen is available only to authenticated users.
7. Do not store bookmarks in browser storage. The backend CustomSessionService is the source of truth.

## Phase 11 – Final Integration and Assignment Compliance

1. Connect all Angular screens to the existing backend.
2. Ensure login, search, add bookmark, list bookmarks and remove bookmark work together.
3. Add navigation between Search and Bookmarks.
4. Ensure logout returns the user to login.
5. Handle API errors consistently.
6. Ensure the UI is responsive and clean using Angular Material.
7. Keep the design professional and simple. Avoid unnecessary animations and visual complexity.
8. Run:

- dotnet build
- npm build
9. Fix all compilation/build errors.
10. Do not create or run automated tests.

## Documentation and Delivery
Update README.md to accurately describe the actual implementation, including:

- Project overview and architecture.
- Prerequisites and versions.
- Exact backend and frontend run commands.
- Configuration instructions.
- Demo users and passwords, if appropriate for the assignment.
- API endpoints.
- JWT authentication.
- Custom in-memory session behavior and its limitation that data is lost when the backend restarts.
Update docs/prompts.md:

- Preserve previously recorded prompts.
- Add the actual prompts used during these phases.
- Do not invent prompts or claim that prompts were used when they were not.
Check .gitignore and ensure no secrets, signing keys, node_modules, bin or obj folders are committed.

## Final Report
When everything is complete, provide:

1. Summary of implemented functionality.
2. List of important files created.
3. Actual dotnet build result.
4. Actual npm build result.
5. Any remaining known limitations.
6. Confirmation that the project is ready for manual end-to-end verification.
Do not publish to GitHub or send emails. We will handle those separately.

Complete all phases without stopping for approval between phases.
```

Progress: login, JWT session handling, a backend-only interceptor, route guard,
search, reusable repository cards, bookmarks, and logout were implemented.
Documentation and ignore rules were updated. The .NET build succeeded with zero
warnings and errors, and the Angular production build succeeded without a
bundle-budget warning. No automated tests or manual end-to-end checks were run,
as requested. The workspace is not a Git repository, so committed history could
not be inspected.

## Final verification and alignment

**2026-12-28 — Pre-submission verification prompt (summary):** Inventory the
project files, build both applications, run ten API checks and inspect the
frontend. Report a requirements checklist and submission verdict without
changing, creating or deleting code or files.

**2026-12-28 — Assignment alignment prompt (summary):** Align the project with
the original assignment, keeping demo login as the minimal JWT implementation
and complete per-user bookmarks in memory. Use a search gallery with a
bookmark button on each card and a separate bookmarks screen; remove extras,
update the README, build and manually verify the project, then commit and push.

**2026-12-28 — Card enrichment prompt (summary):** Show a two-line description
and available stars, forks and language on search and bookmark cards, while
retaining the View link, bookmark actions and complete stored repository object.
Build the frontend, visually check long and empty descriptions, commit and push.
