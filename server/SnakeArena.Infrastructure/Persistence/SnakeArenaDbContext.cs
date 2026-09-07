using Microsoft.EntityFrameworkCore;
using SnakeArena.Domain.Entities;

namespace SnakeArena.Infrastructure.Persistence;

public sealed class SnakeArenaDbContext : DbContext
{
  public SnakeArenaDbContext(
    DbContextOptions<SnakeArenaDbContext> options
  ) : base(options)
  {
  }

  public DbSet<Player> Players => Set<Player>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.ApplyConfigurationsFromAssembly(
      typeof(SnakeArenaDbContext).Assembly
    );
  }
}