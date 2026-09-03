using SnakeArena.Domain.Entities;

namespace SnakeArena.Tests.Domain;

public sealed class PlayerTests
{
  [Fact]
  public void Constructor_WithValidName_CreatesPlayer()
  {
    var player = new Player("Shrishti");

    Assert.NotEqual(Guid.Empty, player.Id);
    Assert.Equal("Shrishti", player.DisplayName);
    Assert.Equal(0, player.HighestScore);
    Assert.Equal(0, player.TotalMatches);
  }

  [Fact]
  public void Constructor_WithShortName_ThrowsException()
  {
    var action = () => new Player("A");

    Assert.Throws<ArgumentException>(action);
  }

  [Fact]
  public void RecordMatch_WithNewHighScore_UpdatesStatistics()
  {
    var player = new Player("Player One");

    player.RecordMatch(120);

    Assert.Equal(1, player.TotalMatches);
    Assert.Equal(120, player.HighestScore);
  }

  [Fact]
  public void RecordMatch_WithLowerScore_PreservesHighScore()
  {
    var player = new Player("Player One");

    player.RecordMatch(120);
    player.RecordMatch(70);

    Assert.Equal(2, player.TotalMatches);
    Assert.Equal(120, player.HighestScore);
  }
}