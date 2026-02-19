namespace ChallengeSnoop.Models.DTOs;

public class GameMoveDto
{
    public int Position { get; set; } // 0-8
    public required string Player { get; set; } // "X" or "O"
}
