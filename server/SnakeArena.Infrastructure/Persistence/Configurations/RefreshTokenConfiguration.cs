using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SnakeArena.Infrastructure.Identity;

namespace SnakeArena.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
  public void Configure(EntityTypeBuilder<RefreshToken> builder)
  {
    
    builder.ToTable("RefreshTokens");

    builder.HasKey(token => token.Id);

    builder.Property(token => token.TokenHash)
      .IsRequired()
      .HasMaxLength(64);

    builder.Property(token => token.ReplacedByTokenHash)
      .HasMaxLength(64);

    builder.Property(token => token.CreatedAtUtc)
      .IsRequired();

    builder.Property(token => token.ExpiresAtUtc)
      .IsRequired();

    builder.HasIndex(token => token.TokenHash)
      .IsUnique();

    builder.HasIndex(token => token.ExpiresAtUtc);

    builder.Ignore(token => token.IsActive);

    builder.HasOne(token => token.User)
      .WithMany(user => user.RefreshTokens)
      .HasForeignKey(token => token.UserId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}