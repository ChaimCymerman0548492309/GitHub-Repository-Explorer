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
var usingDevelopmentSigningKey = builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(signingKey);

if (usingDevelopmentSigningKey)
{
    // Public, predictable key for local development only; never use it in a deployed environment.
    signingKey = "DEVELOPMENT-ONLY-INSECURE-KEY-DO-NOT-USE-IN-PRODUCTION";
}

if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException("JWT issuer and audience must be configured.");
}

if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
{
    throw new InvalidOperationException(
        "Configure Jwt:SigningKey outside source control with at least 32 UTF-8 bytes.");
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
// Validate the token before controllers use its user ID to isolate bookmarks.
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
builder.Services.AddSingleton<DemoUserService>();
builder.Services.AddSingleton<CustomSessionService>();
builder.Services.AddSingleton(new JwtService(issuer, audience, signingKey, expirationMinutes));
builder.Services.AddHttpClient<GitHubService>(client =>
{
    client.BaseAddress = new Uri("https://api.github.com/");
    client.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubRepositoryExplorer/1.0");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
    client.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();

if (usingDevelopmentSigningKey)
{
    app.Logger.LogWarning("Using the public development-only JWT signing key. Do not use it outside local development.");
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
