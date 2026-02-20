namespace ChallengeSnoop.Models.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Agrega esta propiedad si no existe
    public required string Email { get; set; }
    public required string Username { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Relationships
    public ICollection<GameMatch> MatchesAsPlayer1 { get; set; } = new List<GameMatch>();
    public ICollection<GameMatch> MatchesAsPlayer2 { get; set; } = new List<GameMatch>();
    public ICollection<GameStatistic> Statistics { get; set; } = new List<GameStatistic>();
}
