namespace ChallengeSnoop.Models.DTOs;

public class MatchHistoryDto
{
    public required string Opponent { get; set; }
    public required string Result { get; set; } // "WIN", "LOSS", "DRAW"
    public required DateTime Date { get; set; }
}
