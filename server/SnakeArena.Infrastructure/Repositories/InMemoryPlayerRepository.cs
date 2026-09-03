using System.Collections.Concurrent;
using SnakeArena.Application.Abstractions;
using SnakeArena.Domain.Entities;

namespace SnakeArena.Infrastructure.Repositories;

public sealed class InMemoryPlayerRepository : IPlayerRepository
{
  private readonly ConcurrentDictionary<Guid, Player> _players = new();

  public Task<IReadOnlyCollection<Player>> GetAllAsync(
    CancellationToken cancellationToken = default
  )
  {
    IReadOnlyCollection<Player> players = _players.Values.ToArray();

    return Task.FromResult(players);
  }

  public Task<Player?> GetByIdAsync(
    Guid id,
    CancellationToken cancellationToken = default
  )
  {
    _players.TryGetValue(id, out var player);

    return Task.FromResult(player);
  }

  public Task AddAsync(
    Player player,
    CancellationToken cancellationToken = default
  )
  {
    _players[player.Id] = player;

    return Task.CompletedTask;
  }
}