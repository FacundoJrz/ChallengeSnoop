using ChallengeSnoop.Models.DTOs;
using ChallengeSnoop.Models.Entities;
using ChallengeSnoop.DataAccess.Repositories;

namespace ChallengeSnoop.Logic;

public interface IGameService
{
    Task<GameMatch> CreateMatchAsync(int player1Id, int player2Id);
    Task<GameMatch> UpdateMatchAsync(GameMatch gameMatch);
    Task EndMatchAsync(int matchId, int? winnerId, bool isDraw);
    Task<UserStatsResponse> GetUserStatsAsync(int userId);
}

public class GameService : IGameService
{
    private readonly IGameMatchRepository _matchRepository;
    private readonly IGameStatisticRepository _statisticRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<GameService> _logger;

    public GameService(
        IGameMatchRepository matchRepository,
        IGameStatisticRepository statisticRepository,
        IUserRepository userRepository,
        ILogger<GameService> logger)
    {
        _matchRepository = matchRepository;
        _statisticRepository = statisticRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<GameMatch> CreateMatchAsync(int player1Id, int player2Id)
    {
        var gameMatch = new GameMatch
        {
            Player1Id = player1Id,
            Player2Id = player2Id,
            Board = "[null, null, null, null, null, null, null, null, null]"
        };

        return await _matchRepository.CreateAsync(gameMatch);
    }

    public async Task<GameMatch> UpdateMatchAsync(GameMatch gameMatch)
    {
        return await _matchRepository.UpdateAsync(gameMatch);
    }

    public async Task EndMatchAsync(int matchId, int? winnerId, bool isDraw)
    {
        var match = await _matchRepository.GetByIdAsync(matchId);
        if (match == null)
            throw new InvalidOperationException("Match not found");

        match.WinnerId = winnerId;
        match.IsDraw = isDraw;
        match.EndedAt = DateTime.UtcNow;

        await _matchRepository.UpdateAsync(match);

        // Update statistics
        await UpdateStatisticsAsync(match);

        _logger.LogInformation($"Match {matchId} ended. Winner: {winnerId}, Draw: {isDraw}");
    }

    private async Task UpdateStatisticsAsync(GameMatch match)
    {
        var player1Stats = await _statisticRepository.GetByUserIdAsync(match.Player1Id);
        var player2Stats = await _statisticRepository.GetByUserIdAsync(match.Player2Id);

        if (player1Stats == null || player2Stats == null)
            throw new InvalidOperationException("User statistics not found");

        if (match.IsDraw)
        {
            player1Stats.Draws++;
            player2Stats.Draws++;
        }
        else if (match.WinnerId == match.Player1Id)
        {
            player1Stats.Wins++;
            player2Stats.Losses++;
        }
        else if (match.WinnerId == match.Player2Id)
        {
            player1Stats.Losses++;
            player2Stats.Wins++;
        }

        await _statisticRepository.UpdateAsync(player1Stats);
        await _statisticRepository.UpdateAsync(player2Stats);
    }

    public async Task<UserStatsResponse> GetUserStatsAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new InvalidOperationException("User not found");

        var stats = await _statisticRepository.GetByUserIdAsync(userId);
        if (stats == null)
            throw new InvalidOperationException("User statistics not found");

        var matches = await _matchRepository.GetUserMatchesAsync(userId);

        var matchHistory = new List<MatchHistoryDto>();
        foreach (var match in matches)
        {
            var opponent = match.Player1Id == userId ? match.Player2 : match.Player1;
            string result = "DRAW";

            if (!match.IsDraw && match.WinnerId.HasValue)
            {
                result = match.WinnerId == userId ? "WIN" : "LOSS";
            }

            matchHistory.Add(new MatchHistoryDto
            {
                Opponent = opponent?.Username ?? "Unknown",
                Result = result,
                Date = match.CreatedAt
            });
        }

        return new UserStatsResponse
        {
            Username = user.Username,
            Wins = stats.Wins,
            Losses = stats.Losses,
            Draws = stats.Draws,
            MatchHistory = matchHistory
        };
    }
}
