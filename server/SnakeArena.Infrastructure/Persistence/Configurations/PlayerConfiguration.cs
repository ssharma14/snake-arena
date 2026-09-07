using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnakeArena.Domain.Entities;

namespace SnakeArena.Infrastructure.Persistence.Configurations;

public sealed class PlayerConfiguration :
  IEntityTypeConfiguration<Player>
{
  public void Configure(EntityTypeBuilder<Player> builder)
  {
    builder.ToTable("Players");

    builder.HasKey(player => player.Id);

    builder.Property(player => player.Id)
      .ValueGeneratedNever();

    builder.Property(player => player.DisplayName)
      .HasMaxLength(30)
      .IsRequired();

    builder.Property(player => player.HighestScore)
      .IsRequired();

    builder.Property(player => player.TotalMatches)
      .IsRequired();

    builder.Property(player => player.CreatedAtUtc)
      .IsRequired();

    builder.HasIndex(player => player.DisplayName)
      .IsUnique();
  }
}