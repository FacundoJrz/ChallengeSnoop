using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using ChallengeSnoop.Logic;

namespace ChallengeSnoop.Hubs
{
    [Authorize] // Only authenticated connections with JWT
    public class GameHub : Hub
    {
        private readonly MatchmakingService _matchmakingService;
        private readonly GameLogicService _gameLogicService;
        private readonly GameService _gameService;

        public GameHub(
            MatchmakingService matchmakingService,
            GameLogicService gameLogicService,
            GameService gameService)
        {
            _matchmakingService = matchmakingService;
            _gameLogicService = gameLogicService;
            _gameService = gameService;
        }

        // 1. Invoked by Frontend when clicking "Find Match"
        public async Task FindMatch()
        {
            var userId = Context.UserIdentifier;
            if (string.IsNullOrEmpty(userId)) return;

            var connectionId = Context.ConnectionId;
            var matchId = _matchmakingService.FindOrCreateMatch(userId, connectionId);

            if (matchId != null)
            {
                var opponentConnectionId = _matchmakingService.GetOpponentConnectionId(matchId, userId);

                // Group both players in a "room" (Group) with the match ID
                await Groups.AddToGroupAsync(connectionId, matchId);
                await Groups.AddToGroupAsync(opponentConnectionId, matchId);

                _gameLogicService.StartGame(matchId, userId, _matchmakingService.GetOpponentId(matchId, userId));

                // Notify the room that the game started and send initial data
                await Clients.Group(matchId).SendAsync("GameStarted", new
                {
                    MatchId = matchId,
                    Message = "Match found!"
                });
            }
            else
            {
                // If no opponents, keep waiting
                await Clients.Caller.SendAsync("WaitingForOpponent", "Searching for an opponent...");
            }
        }

        // 2. Invoked by Frontend when clicking a cell
        public async Task MakeMove(string matchId, int row, int col)
        {
            var userId = Context.UserIdentifier;
            if (string.IsNullOrEmpty(userId)) return;

            var playResult = _gameLogicService.ProcessMove(matchId, userId, row, col);

            if (playResult.IsValid)
            {
                await Clients.Group(matchId).SendAsync("MoveMade", new { Row = row, Col = col, PlayerId = userId });

                if (playResult.IsGameOver)
                {
                    await _gameService.SaveMatchResultAsync(
                        matchId,
                        playResult.Player1Id,
                        playResult.Player2Id,
                        playResult.WinnerId,
                        playResult.IsDraw);

                    await Clients.Group(matchId).SendAsync("GameOver", new { WinnerId = playResult.WinnerId, IsDraw = playResult.IsDraw });
                    _gameLogicService.EndGame(matchId);
                }
            }
            else
            {
                await Clients.Caller.SendAsync("InvalidMove", "Move not allowed or not your turn.");
            }
        }

        // 3. Basic cleanup in case the user closes the tab
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(userId))
            {
                _matchmakingService.RemoveFromQueue(userId);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}