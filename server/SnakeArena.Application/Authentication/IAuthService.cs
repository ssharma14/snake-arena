namespace SnakeArena.Application.Authentication;

public interface IAuthService
{
  Task<AuthResult> RegisterAsync(
    RegisterCommand command,
    CancellationToken cancellationToken = default
  );

  Task<AuthResult> LoginAsync(
    LoginCommand command,
    CancellationToken cancellationToken = default
  );

  Task<AuthResult> RefreshTokenAsync(
    string refreshToken,
    CancellationToken cancellationToken = default
  );

  Task LogoutAsync(
    string refreshToken,
    CancellationToken cancellationToken = default
  );
}