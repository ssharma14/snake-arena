using Microsoft.AspNetCore.Mvc;
using SnakeArena.Api.Contracts.Players;
using SnakeArena.Application.Abstractions;
using SnakeArena.Domain.Entities;

namespace SnakeArena.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PlayersController : ControllerBase
{
  private readonly IPlayerRepository _playerRepository;

  public PlayersController(IPlayerRepository playerRepository)
  {
    _playerRepository = playerRepository;
  }

  [HttpGet]
  [ProducesResponseType<IReadOnlyCollection<PlayerResponse>>(
    StatusCodes.Status200OK
  )]
  public async Task<ActionResult<IReadOnlyCollection<PlayerResponse>>> GetAll(
    CancellationToken cancellationToken
  )
  {
    var players = await _playerRepository.GetAllAsync(cancellationToken);

    var response = players
      .Select(MapPlayer)
      .ToArray();

    return Ok(response);
  }

  [HttpGet("{id:guid}")]
  [ProducesResponseType<PlayerResponse>(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<ActionResult<PlayerResponse>> GetById(
    Guid id,
    CancellationToken cancellationToken
  )
  {
    var player = await _playerRepository.GetByIdAsync(
      id,
      cancellationToken
    );

    return player is null
      ? NotFound()
      : Ok(MapPlayer(player));
  }

  [HttpPost]
  [ProducesResponseType<PlayerResponse>(StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<ActionResult<PlayerResponse>> Create(
    CreatePlayerRequest request,
    CancellationToken cancellationToken
  )
  {
    var player = new Player(request.DisplayName);

    await _playerRepository.AddAsync(player, cancellationToken);

    var response = MapPlayer(player);

    return CreatedAtAction(
      nameof(GetById),
      new { id = player.Id },
      response
    );
  }

  private static PlayerResponse MapPlayer(Player player)
  {
    return new PlayerResponse(
      player.Id,
      player.DisplayName,
      player.HighestScore,
      player.TotalMatches,
      player.CreatedAtUtc
    );
  }
}