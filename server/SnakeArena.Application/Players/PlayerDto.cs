namespace SnakeArena.Application.Players;

public sealed record PlayerDto(
  Guid Id,
  string DisplayName,
  int HighestScore,
  int TotalMatches,
  DateTime CreatedAtUtc
);