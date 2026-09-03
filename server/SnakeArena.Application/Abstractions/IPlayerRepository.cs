using SnakeArena.Domain.Entities;

namespace SnakeArena.Application.Abstractions;

public interface IPlayerRepository
{
  Task<IReadOnlyCollection<Player>> GetAllAsync(
    CancellationToken cancellationToken = default
  );

  Task<Player?> GetByIdAsync(
    Guid id,
    CancellationToken cancellationToken = default
  );

  Task AddAsync(
    Player player,
    CancellationToken cancellationToken = default
  );
}