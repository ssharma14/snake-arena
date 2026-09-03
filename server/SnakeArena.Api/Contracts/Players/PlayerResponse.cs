namespace SnakeArena.Api.Contracts.Players;

public sealed record PlayerResponse(
  Guid Id,
  string DisplayName,
  int HighestScore,
  int TotalMatches,
  DateTime CreatedAtUtc
);