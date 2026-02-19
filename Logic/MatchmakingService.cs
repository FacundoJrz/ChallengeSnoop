using System.Collections.Concurrent;

namespace ChallengeSnoop.Logic;

public interface IMatchmakingService
{
    void AddPlayerToQueue(string connectionId, int userId);
    void RemovePlayerFromQueue(string connectionId);
    (int player1UserId, int player2UserId)? FindMatch();
}

public class MatchmakingService : IMatchmakingService
{
    private readonly ConcurrentQueue<(string connectionId, int userId)> _waitingQueue = new();
    private readonly ConcurrentDictionary<string, int> _playerConnections = new();
    private readonly ILogger<MatchmakingService> _logger;

    public MatchmakingService(ILogger<MatchmakingService> logger)
    {
        _logger = logger;
    }

    public void AddPlayerToQueue(string connectionId, int userId)
    {
        _waitingQueue.Enqueue((connectionId, userId));
        _playerConnections.TryAdd(connectionId, userId);
        _logger.LogInformation($"Player {userId} added to queue. Queue size: {_waitingQueue.Count}");
    }

    public void RemovePlayerFromQueue(string connectionId)
    {
        _playerConnections.TryRemove(connectionId, out _);
        _logger.LogInformation($"Player removed from queue. Queue size: {_waitingQueue.Count}");
    }

    public (int player1UserId, int player2UserId)? FindMatch()
    {
        if (_waitingQueue.Count < 2)
            return null;

        if (_waitingQueue.TryDequeue(out var player1) && _waitingQueue.TryDequeue(out var player2))
        {
            _playerConnections.TryRemove(player1.connectionId, out _);
            _playerConnections.TryRemove(player2.connectionId, out _);

            _logger.LogInformation($"Match found: {player1.userId} vs {player2.userId}");
            return (player1.userId, player2.userId);
        }

        return null;
    }
}
