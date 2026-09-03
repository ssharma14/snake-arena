using System.ComponentModel.DataAnnotations;

namespace SnakeArena.Api.Contracts.Players;

public sealed record CreatePlayerRequest(
  [Required]
  [StringLength(30, MinimumLength = 3)]
  string DisplayName
);