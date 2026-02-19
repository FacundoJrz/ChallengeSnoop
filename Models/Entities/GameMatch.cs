namespace ChallengeSnoop.Models.Entities;

public class GameMatch
{
    public int Id { get; set; }
    public int Player1Id { get; set; }
    public int Player2Id { get; set; }
    public int? WinnerId { get; set; }
    public bool IsDraw { get; set; }
    public string? Board { get; set; } // JSON array of 9 positions: ["X", "O", null, ...]
    public DateTime CreatedAt { get; set; }
    public DateTime? EndedAt { get; set; }

    // Relationships
    public User? Player1 { get; set; }
    public User? Player2 { get; set; }
    public User? Winner { get; set; }
}
