using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SnakeArena.Api.Contracts.Authentication;
using SnakeArena.Application.Authentication;

namespace SnakeArena.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
  private readonly IAuthService _authService;

  public AuthController(IAuthService authService)
  {
    _authService = authService;
  }

  [AllowAnonymous]
  [HttpPost("register")]
  public async Task<IActionResult> Register(
    RegisterRequest request,
    CancellationToken cancellationToken
  )
  {
    var command = new RegisterCommand(
      request.Email,
      request.Password,
      request.DisplayName
    );

    var result = await _authService.RegisterAsync(
      command,
      cancellationToken
    );

    return result.Succeeded
      ? Ok(result)
      : BadRequest(new { errors = result.Errors });
  }

  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<IActionResult> Login(
    LoginRequest request,
    CancellationToken cancellationToken
  )
  {
    var command = new LoginCommand(
      request.Email,
      request.Password
    );

    var result = await _authService.LoginAsync(
      command,
      cancellationToken
    );

    return result.Succeeded
      ? Ok(result)
      : Unauthorized(new { errors = result.Errors });
  }

  [Authorize]
  [HttpGet("me")]
  public IActionResult Me()
  {
    return Ok(new
    {
      userId = User.FindFirstValue("sub"),
      email = User.FindFirstValue("email"),
      playerId = User.FindFirstValue("playerId")
    });
  }
}