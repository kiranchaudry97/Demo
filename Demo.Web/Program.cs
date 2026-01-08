// Program.cs configureert de webapi en dependency injection.
// Korte uitleg (NL):
// - Registreert services en DbContext
// - Configureert authenticatie/autoristie (JWT)
// - Voert migraties uit bij startup
using Demo.Web.Services;
using Demo.Web.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// JWT configuration
var jwtKey = builder.Configuration["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_SIGNING_KEY");
if (string.IsNullOrEmpty(jwtKey))
{
    // do not throw here to allow dev scenarios; AuthController will fail if missing
}
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "demo";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "demo_clients";

if (!string.IsNullOrEmpty(jwtKey))
{
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true
        };
    });

    builder.Services.AddAuthorization(opts =>
    {
        opts.AddPolicy("AdminPolicy", policy => policy.RequireRole("admin"));
    });
}
// RabbitMQ connection factory will be created dynamically inside the producer (to avoid version/API conflicts)
builder.Services.AddSingleton<RabbitMqConnectionHolder>();
builder.Services.AddSingleton<OrderOrchestrator>();
builder.Services.AddSingleton<RabbitMqProducer>();
builder.Services.AddSingleton<SapIdocService>();
builder.Services.AddSingleton<ApiKeyService>();
builder.Services.AddSingleton<ValidationService>();
builder.Services.AddSingleton<SqliteFallbackQueueService>();
builder.Services.AddSingleton<MessagingTopology>();

// EF Core DbContext - domain database for books/customers/orders
var conn = builder.Configuration.GetConnectionString("Default") ?? $"Data Source={System.IO.Path.Combine(System.IO.Path.GetTempPath(), "appdomain.db")}";
builder.Services.AddDbContext<Demo.Web.Data.AppDbContext>(options => options.UseSqlite(conn));

var app = builder.Build();

// Apply EF migrations at startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Demo.Web.Data.AppDbContext>();
    db.Database.Migrate();

    // Initialize RabbitMQ topology
    var topology = scope.ServiceProvider.GetRequiredService<MessagingTopology>();
    topology.Initialize();
}

app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();
app.Run();
