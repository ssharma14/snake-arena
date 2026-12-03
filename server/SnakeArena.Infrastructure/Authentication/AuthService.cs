using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SnakeArena.Application.Authentication;
using SnakeArena.Domain.Entities;
using SnakeArena.Infrastructure.Identity;
using SnakeArena.Infrastructure.Persistence;
using System.Security.Cryptography;

namespace SnakeArena.Infrastructure.Authentication;

public sealed class AuthService : IAuthService
{
  private readonly UserManager<ApplicationUser> _userManager;
  private readonly SignInManager<ApplicationUser> _signInManager;
  private readonly SnakeArenaDbContext _dbContext;
  private readonly JwtOptions _jwtOptions;

  public AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    SnakeArenaDbContext dbContext,
    IOptions<JwtOptions> jwtOptions
  )
  {
    _userManager = userManager;
    _signInManager = signInManager;
    _dbContext = dbContext;
    _jwtOptions = jwtOptions.Value;
  }

  public async Task<AuthResult> RegisterAsync(
    RegisterCommand command,
    CancellationToken cancellationToken = default
  )
  {
    var normalizedEmail = command.Email.Trim().ToLowerInvariant();
    var normalizedDisplayName = command.DisplayName.Trim();

    var existingUser = await _userManager.FindByEmailAsync(
      normalizedEmail
    );

    if (existingUser is not null)
    {
      return Failure("An account with this email already exists.");
    }

    var displayNameExists = await _dbContext.Players.AnyAsync(
      player => player.DisplayName == normalizedDisplayName,
      cancellationToken
    );

    if (displayNameExists)
    {
      return Failure("This display name is already in use.");
    }

    await using var transaction =
      await _dbContext.Database.BeginTransactionAsync(
        cancellationToken
      );

    var player = new Player(normalizedDisplayName);

    _dbContext.Players.Add(player);
    await _dbContext.SaveChangesAsync(cancellationToken);

    var user = new ApplicationUser
    {
      Id = Guid.NewGuid(),
      UserName = normalizedEmail,
      Email = normalizedEmail,
      PlayerId = player.Id
    };

    var identityResult = await _userManager.CreateAsync(
      user,
      command.Password
    );

    if (!identityResult.Succeeded)
    {
      await transaction.RollbackAsync(cancellationToken);

      return new AuthResult(
        false,
        null,
        null,
        identityResult.Errors
          .Select(error => error.Description)
          .ToArray()
      );
    }

    var authResult = await CreateSessionAsync(
      user,
      cancellationToken
    );

    await transaction.CommitAsync(cancellationToken);

    return authResult;
  }

  public async Task<AuthResult> LoginAsync(
    LoginCommand command,
    CancellationToken cancellationToken = default
  )
  {
    var normalizedEmail = command.Email.Trim().ToLowerInvariant();

    var user = await _userManager.FindByEmailAsync(normalizedEmail);

    if (user is null)
    {
      return Failure("Invalid email or password.");
    }

    var result = await _signInManager.CheckPasswordSignInAsync(
      user,
      command.Password,
      lockoutOnFailure: true
    );

    if (!result.Succeeded)
    {
      return Failure("Invalid email or password.");
    }

    return await CreateSessionAsync(
      user,
      cancellationToken
    );
  }

  private AuthResult CreateToken(ApplicationUser user)
  {
    if (string.IsNullOrWhiteSpace(_jwtOptions.Key))
    {
      throw new InvalidOperationException(
        "The JWT signing key is missing."
      );
    }

    var expiresAtUtc = DateTime.UtcNow.AddMinutes(
      _jwtOptions.AccessTokenMinutes
    );

    var claims = new[]
    {
      new Claim(
        JwtRegisteredClaimNames.Sub,
        user.Id.ToString()
      ),
      new Claim(
        JwtRegisteredClaimNames.Email,
        user.Email ?? string.Empty
      ),
      new Claim(
        "playerId",
        user.PlayerId.ToString()
      ),
      new Claim(
        JwtRegisteredClaimNames.Jti,
        Guid.NewGuid().ToString()
      )
    };

    var signingKey = new SymmetricSecurityKey(
      Encoding.UTF8.GetBytes(_jwtOptions.Key)
    );

    var credentials = new SigningCredentials(
      signingKey,
      SecurityAlgorithms.HmacSha256
    );

    var token = new JwtSecurityToken(
      issuer: _jwtOptions.Issuer,
      audience: _jwtOptions.Audience,
      claims: claims,
      notBefore: DateTime.UtcNow,
      expires: expiresAtUtc,
      signingCredentials: credentials
    );

    var encodedToken = new JwtSecurityTokenHandler()
      .WriteToken(token);

    return new AuthResult(
      true,
      encodedToken,
      expiresAtUtc,
      Array.Empty<string>()
    );
  }

  private static AuthResult Failure(string error)
  {
    return new AuthResult(
      false,
      null,
      null,
      new[] { error }
    );
  }
}