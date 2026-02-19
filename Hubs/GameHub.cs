using ChallengeSnoop.Models.DTOs;
using Microsoft.AspNetCore.SignalR;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using ChallengeSnoop.Logic;

namespace ChallengeSnoop.Hubs;

public class GameHub : Hub
{
    private readonly IGameService _gameService;
    private readonly IGameLogicService _gameLogicService;
    private readonly IMatchmakingService _matchmakingService;
    private readonly IAuthenticationService _authService;
    private readonly ILogger<GameHub> _logger;

    private static readonly Dictionary<int, GameSession> _activeSessions = new();
    private static readonly Dictionary<string, int> _connectionToUser = new();

    public GameHub(
        IGameService gameService,
        IGameLogicService gameLogicService,
        IMatchmakingService matchmakingService,
        IAuthenticationService authService,
        ILogger<GameHub> logger)
    {
        _gameService = gameService;
        _gameLogicService = gameLogicService;
        _matchmakingService = matchmakingService;
        _authService = authService;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
        _logger.LogInformation($"Client connected: {Context.ConnectionId}");
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (_connectionToUser.TryGetValue(Context.ConnectionId, out var userId))
        {
            _connectionToUser.Remove(Context.ConnectionId);
            _matchmakingService.RemovePlayerFromQueue(Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
        _logger.LogInformation($"Client disconnected: {Context.ConnectionId}");
    }

    public async Task Authenticate(string token)
    {
        if (!_authService.ValidateJwtToken(token, out var principal))
        {
            await Clients.Caller.SendAsync("AuthenticationFailed", "Invalid token");
            return;
        }

        var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out var userId))
        {
            _connectionToUser[Context.ConnectionId] = userId;
            await Clients.Caller.SendAsync("AuthenticationSuccess", userId);
            _logger.LogInformation($"User {userId} authenticated on connection {Context.ConnectionId}");
        }
    }

    public async Task SearchGame()
    {
        if (!_connectionToUser.TryGetValue(Context.ConnectionId, out var userId))
        {
            await Clients.Caller.SendAsync("Error", "Not authenticated");
            return;
        }

        _matchmakingService.AddPlayerToQueue(Context.ConnectionId, userId);
        await Clients.Caller.SendAsync("SearchingGame", "Waiting for opponent...");

        var match = _matchmakingService.FindMatch();
        if (match.HasValue)
        {
            await StartGame(match.Value.player1UserId, match.Value.player2UserId);
        }
    }

    private async Task StartGame(int player1Id, int player2Id)
    {
        var gameMatch = await _gameService.CreateMatchAsync(player1Id, player2Id);

        var session = new GameSession
        {
            MatchId = gameMatch.Id,
            Player1Id = player1Id,
            Player2Id = player2Id,
            Board = JsonSerializer.Deserialize<List<string?>>(gameMatch.Board!) ?? new List<string?>(),
            CurrentTurn = "X"
        };

        _activeSessions[gameMatch.Id] = session;

        var player1Connection = _connectionToUser.FirstOrDefault(x => x.Value == player1Id).Key;
        var player2Connection = _connectionToUser.FirstOrDefault(x => x.Value == player2Id).Key;

        if (player1Connection != null && player2Connection != null)
        {
            await Clients.Client(player1Connection).SendAsync("GameStarted", new
            {
                matchId = gameMatch.Id,
                player = "X",
                opponent = player2Id,
                board = session.Board
            });

            await Clients.Client(player2Connection).SendAsync("GameStarted", new
            {
                matchId = gameMatch.Id,
                player = "O",
                opponent = player1Id,
                board = session.Board
            });

            _logger.LogInformation($"Game {gameMatch.Id} started: Player {player1Id} vs Player {player2Id}");
        }
    }

    public async Task MakeMove(int matchId, int position, string player)
    {
        if (!_connectionToUser.TryGetValue(Context.ConnectionId, out var userId))
        {
            await Clients.Caller.SendAsync("Error", "Not authenticated");
            return;
        }

        if (!_activeSessions.TryGetValue(matchId, out var session))
        {
            await Clients.Caller.SendAsync("Error", "Match not found");
            return;
        }

        // Validate move
        if (session.CurrentTurn != player)
        {
            await Clients.Caller.SendAsync("Error", "Not your turn");
            return;
        }

        if (!_gameLogicService.IsValidMove(session.Board, position))
        {
            await Clients.Caller.SendAsync("Error", "Invalid move");
            return;
        }

        // Apply move
        session.Board[position] = player;

        // Check for winner
        if (_gameLogicService.CheckWinner(session.Board, player))
        {
            await EndGame(matchId, userId, isDraw: false);
            return;
        }

        // Check for draw
        if (_gameLogicService.IsBoardFull(session.Board))
        {
            await EndGame(matchId, winnerId: null, isDraw: true);
            return;
        }

        // Switch turn
        session.CurrentTurn = player == "X" ? "O" : "X";

        // Notify both players
        var boardJson = JsonSerializer.Serialize(session.Board);
        await Clients.Group($"match_{matchId}").SendAsync("MoveMade", new
        {
            position,
            player,
            board = session.Board,
            nextTurn = session.CurrentTurn
        });
    }

    private async Task EndGame(int matchId, int? winnerId, bool isDraw)
    {
        if (!_activeSessions.TryGetValue(matchId, out var session))
            return;

        await _gameService.EndMatchAsync(matchId, winnerId, isDraw);
        _activeSessions.Remove(matchId);

        var result = isDraw ? "DRAW" : (winnerId == session.Player1Id ? "PLAYER1_WIN" : "PLAYER2_WIN");

        var player1Connection = _connectionToUser.FirstOrDefault(x => x.Value == session.Player1Id).Key;
        var player2Connection = _connectionToUser.FirstOrDefault(x => x.Value == session.Player2Id).Key;

        if (player1Connection != null)
        {
            await Clients.Client(player1Connection).SendAsync("GameEnded", new
            {
                result,
                winner = winnerId,
                board = session.Board
            });
        }

        if (player2Connection != null)
        {
            await Clients.Client(player2Connection).SendAsync("GameEnded", new
            {
                result,
                winner = winnerId,
                board = session.Board
            });
        }

        _logger.LogInformation($"Game {matchId} ended. Result: {result}");
    }
}

public class GameSession
{
    public int MatchId { get; set; }
    public int Player1Id { get; set; }
    public int Player2Id { get; set; }
    public List<string?> Board { get; set; } = new();
    public string CurrentTurn { get; set; } = "X";
}
