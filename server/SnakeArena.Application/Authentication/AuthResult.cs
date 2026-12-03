namespace SnakeArena.Application.Authentication;

public sealed record AuthResult(
  bool Succeeded,
  string? AccessToken,
  DateTime? AccessTokenExpiresAtUtc,
  string? RefreshToken,
  DateTime? RefreshTokenExpiresAtUtc,
  IReadOnlyCollection<string> Errors
);