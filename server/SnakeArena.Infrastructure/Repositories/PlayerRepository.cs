using Microsoft.EntityFrameworkCore;
using SnakeArena.Application.Abstractions;
using SnakeArena.Domain.Entities;
using SnakeArena.Infrastructure.Persistence;

namespace SnakeArena.Infrastructure.Repositories;

public sealed class PlayerRepository : IPlayerRepository
{
  private readonly SnakeArenaDbContext _dbContext;

  public PlayerRepository(SnakeArenaDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public async Task<IReadOnlyCollection<Player>> GetAllAsync(
    CancellationToken cancellationToken = default
  )
  {
    return await _dbContext.Players
      .AsNoTracking()
      .OrderByDescending(player => player.HighestScore)
      .ThenBy(player => player.DisplayName)
      .ToArrayAsync(cancellationToken);
  }

  public async Task<Player?> GetByIdAsync(
    Guid id,
    CancellationToken cancellationToken = default
  )
  {
    return await _dbContext.Players
      .AsNoTracking()
      .SingleOrDefaultAsync(
        player => player.Id == id,
        cancellationToken
    );
  }

  public async Task AddAsync(
    Player player,
    CancellationToken cancellationToken = default
  )
  {
    await _dbContext.Players.AddAsync(
      player,
      cancellationToken
    );

    await _dbContext.SaveChangesAsync(cancellationToken);
  }
}