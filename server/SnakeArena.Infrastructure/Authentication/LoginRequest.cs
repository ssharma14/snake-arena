using System.ComponentModel.DataAnnotations;

namespace SnakeArena.Api.Contracts.Authentication;

public sealed record LoginRequest(
  [Required]
  [EmailAddress]
  string Email,

  [Required]
  string Password
);