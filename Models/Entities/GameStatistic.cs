namespace ChallengeSnoop.Models.Entities;

public class GameStatistic
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int Draws { get; set; }
    public int GamesPlayed { get; set; } // Total de partidas jugadas
    public DateTime UpdatedAt { get; set; }

    // Relationships
    public User? User { get; set; }
}
