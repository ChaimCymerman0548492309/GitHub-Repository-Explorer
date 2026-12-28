using System.Security.Claims;
using System.Text;
using System.Text.Json;
using GitHubExplorer.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var issuer = builder.Configuration["Jwt:Issuer"];
var audience = builder.Configuration["Jwt:Audience"];
var signingKey = builder.Configuration["Jwt:SigningKey"];

// Development-only fallback so the project runs out of the box (`dotnet run` uses the
// Development launch profile) without first creating a key in user-secrets. This is a
// public, well-known value, not a secret: it is used only in Development and only when
// no valid key is configured. Any other environment must configure a real key.
const string DevelopmentOnlySigningKey = "development-only-signing-key-do-not-use-in-production";

if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException("JWT issuer and audience must be configured.");
}

if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
{
    if (!builder.Environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "Configure Jwt:SigningKey outside source control with at least 32 UTF-8 bytes " +
            "(for example via the Jwt__SigningKey environment variable or a secret provider). " +
            "The development-only fallback key is not available outside Development.");
    }

    signingKey = DevelopmentOnlySigningKey;
}

if (!int.TryParse(builder.Configuration["Jwt:ExpirationMinutes"], out var expirationMinutes) ||
    expirationMinutes <= 0)
{
    throw new InvalidOperationException("Configure Jwt:ExpirationMinutes as a positive integer.");
}

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? throw new InvalidOperationException("Configure at least one CORS origin.");
if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException("Configure at least one CORS origin.");
}

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
// JWT bearer authentication: every protected endpoint validates the token's signature,
// issuer, audience and lifetime, and requires a user ID claim (see OnTokenValidated).
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                if (string.IsNullOrWhiteSpace(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier)))
                {
                    context.Fail("The token must contain a user ID.");
                }

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();
// Singletons: demo users, the custom in-memory bookmark session store, and the JWT issuer
// are shared for the lifetime of the process (bookmarks are lost on restart by design).
builder.Services.AddSingleton<DemoUserService>();
builder.Services.AddSingleton<CustomSessionService>();
builder.Services.AddSingleton(new JwtService(issuer, audience, signingKey, expirationMinutes));
// Typed HttpClient for the server-side GitHub search; the browser never calls GitHub directly.
builder.Services.AddHttpClient<GitHubService>(client =>
{
    client.BaseAddress = new Uri("https://api.github.com/");
    client.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubRepositoryExplorer/1.0");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
    client.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware order matters: CORS first, then authentication populates User from the JWT,
// then authorization enforces [Authorize] on the controllers.
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
