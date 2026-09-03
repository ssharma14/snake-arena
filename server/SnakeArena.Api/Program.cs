using SnakeArena.Application.Abstractions;
using SnakeArena.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

const string ReactDevelopmentPolicy = "ReactDevelopment";

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<
  IPlayerRepository,
  InMemoryPlayerRepository
>();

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