using Microsoft.EntityFrameworkCore;
using SnakeArena.Application.Abstractions;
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

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();