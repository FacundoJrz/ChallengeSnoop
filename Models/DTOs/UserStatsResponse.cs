namespace ChallengeSnoop.Models.DTOs;

public class UserStatsResponse
{
    public required string Username { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int Draws { get; set; }
    public required List<MatchHistoryDto> MatchHistory { get; set; }
}
