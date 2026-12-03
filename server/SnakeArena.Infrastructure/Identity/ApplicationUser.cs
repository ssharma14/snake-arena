using Microsoft.AspNetCore.Identity;

namespace SnakeArena.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
  public Guid PlayerId { get; set; }

  // refresh tokens associated with the user
  public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}