using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SnakeArena.Application.Abstractions;
using SnakeArena.Application.Authentication;
using SnakeArena.Infrastructure.Authentication;
using SnakeArena.Infrastructure.Identity;
using SnakeArena.Infrastructure.Persistence;
using SnakeArena.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

const string ReactDevelopmentPolicy = "ReactDevelopment";

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString(
  "SnakeArena"
) ?? throw new InvalidOperationException(
  "The SnakeArena database connection string is missing."
);

builder.Services.AddDbContext<SnakeArenaDbContext>(options =>
{
  options.UseMySql(
    connectionString,
    ServerVersion.AutoDetect(connectionString)
  );
});

builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 10;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(10);
    })
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<SnakeArenaDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName)
);

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException(
        "JWT configuration is missing."
    );

if (string.IsNullOrWhiteSpace(jwtOptions.Key))
{
    throw new InvalidOperationException(
        "The JWT signing key is missing."
    );
}

builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
  options.MapInboundClaims = false;

  options.TokenValidationParameters =
      new TokenValidationParameters
      {
          ValidateIssuer = true,
          ValidIssuer = jwtOptions.Issuer,

          ValidateAudience = true,
          ValidAudience = jwtOptions.Audience,

          ValidateIssuerSigningKey = true,
          IssuerSigningKey = new SymmetricSecurityKey(
              Encoding.UTF8.GetBytes(jwtOptions.Key)
          ),

          ValidateLifetime = true,
          ClockSkew = TimeSpan.FromSeconds(30)
      };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();

builder.Services.AddCors(options =>
{
  options.AddPolicy(ReactDevelopmentPolicy, policy =>
  {
    policy
      .WithOrigins("http://localhost:5173")
      .AllowAnyHeader()
      .AllowAnyMethod();
  });
});

builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(ReactDevelopmentPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();