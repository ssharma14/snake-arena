using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SnakeArena.Domain.Entities;
using SnakeArena.Infrastructure.Identity;

namespace SnakeArena.Infrastructure.Persistence;

public sealed class SnakeArenaDbContext :
  IdentityDbContext<
    ApplicationUser,
    IdentityRole<Guid>,
    Guid
  >
{
  public SnakeArenaDbContext(
    DbContextOptions<SnakeArenaDbContext> options
  ) : base(options)
  {
  }

  public DbSet<Player> Players => Set<Player>();

  public DbSet<RefreshToken> RefreshTokens =>
    Set<RefreshToken>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.ApplyConfigurationsFromAssembly(
      typeof(SnakeArenaDbContext).Assembly
    );

    modelBuilder.Entity<ApplicationUser>(builder =>
    {
      builder.HasOne<Player>()
        .WithOne()
        .HasForeignKey<ApplicationUser>(
          user => user.PlayerId
        )
        .OnDelete(DeleteBehavior.Cascade);

      builder.HasIndex(user => user.PlayerId)
        .IsUnique();
    });
  }
}