using System.ComponentModel.DataAnnotations;

namespace SnakeArena.Api.Contracts.Authentication;

public sealed record RegisterRequest(
  [Required]
  [EmailAddress]
  string Email,

  [Required]
  [MinLength(10)]
  string Password,

  [Required]
  [StringLength(30, MinimumLength = 3)]
  string DisplayName
);