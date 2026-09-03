namespace SnakeArena.Domain.Entities;

public sealed class Player
{
  private Player()
  {
  }

  public Player(string displayName)
  {
    Id = Guid.NewGuid();
    ChangeDisplayName(displayName);
    CreatedAtUtc = DateTime.UtcNow;
  }

  public Guid Id { get; private set; }

  public string DisplayName { get; private set; } = string.Empty;

  public int HighestScore { get; private set; }

  public int TotalMatches { get; private set; }

  public DateTime CreatedAtUtc { get; private set; }

  public void ChangeDisplayName(string displayName)
  {
    if (string.IsNullOrWhiteSpace(displayName))
    {
      throw new ArgumentException(
        "Display name is required.",
        nameof(displayName)
      );
    }

    var normalizedName = displayName.Trim();

    if (normalizedName.Length is < 3 or > 30)
    {
      throw new ArgumentException(
        "Display name must contain between 3 and 30 characters.",
        nameof(displayName)
      );
    }

    DisplayName = normalizedName;
  }

  public void RecordMatch(int score)
  {
    if (score < 0)
    {
      throw new ArgumentOutOfRangeException(
        nameof(score),
        "Score cannot be negative."
      );
    }

    TotalMatches++;

    if (score > HighestScore)
    {
      HighestScore = score;
    }
  }
}