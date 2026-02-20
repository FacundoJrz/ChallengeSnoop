using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using ChallengeSnoop.Logic;

namespace ChallengeSnoop.Hubs
{
    [Authorize] // Solo conexiones autenticadas con JWT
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

        // 1. Invocado por el Frontend al presionar "Buscar Partida"
        public async Task BuscarPartida()
        {
            var userId = Context.UserIdentifier; // Obtenido automáticamente del JWT
            var connectionId = Context.ConnectionId;

            // Intentamos encontrar un rival en la cola de memoria
            var matchId = _matchmakingService.FindOrCreateMatch(userId, connectionId);

            if (matchId != null)
            {
                var opponentConnectionId = _matchmakingService.GetOpponentConnectionId(matchId, userId);

                // Agrupamos a ambos jugadores en una "sala" (Group) con el ID de la partida
                await Groups.AddToGroupAsync(connectionId, matchId);
                await Groups.AddToGroupAsync(opponentConnectionId, matchId);

                _gameLogicService.StartGame(matchId, userId, _matchmakingService.GetOpponentId(matchId, userId));

                // Avisamos a la sala que empezó y enviamos los datos iniciales
                await Clients.Group(matchId).SendAsync("GameStarted", new
                {
                    MatchId = matchId,
                    Message = "¡Partida encontrada!"
                });
            }
            else
            {
                // Si no hay rivales, queda esperando
                await Clients.Caller.SendAsync("WaitingForOpponent", "Buscando un oponente...");
            }
        }

        // 2. Invocado por el Frontend al clickear una celda
        public async Task RealizarJugada(string matchId, int row, int col)
        {
            var userId = Context.UserIdentifier;

            // Validamos turno y disponibilidad de la celda en memoria
            var playResult = _gameLogicService.ProcessMove(matchId, userId, row, col);

            if (playResult.IsValid)
            {
                // Replicamos el movimiento en las pantallas de ambos
                await Clients.Group(matchId).SendAsync("MoveMade", new { Row = row, Col = col, PlayerId = userId });

                if (playResult.IsGameOver)
                {
                    // Guardamos el resultado definitivo en BD (SQL/Postgres)
                    await _gameService.SaveMatchResultAsync(matchId, playResult.WinnerId, playResult.IsDraw);

                    await Clients.Group(matchId).SendAsync("GameOver", new
                    {
                        WinnerId = playResult.WinnerId,
                        IsDraw = playResult.IsDraw
                    });

                    // Limpiamos la partida de la memoria RAM
                    _gameLogicService.EndGame(matchId);
                }
            }
            else
            {
                await Clients.Caller.SendAsync("InvalidMove", "Movimiento no permitido o no es tu turno.");
            }
        }

        // 3. Limpieza básica por si el usuario cierra la pestaña
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.UserIdentifier;
            _matchmakingService.RemoveFromQueue(userId);

            await base.OnDisconnectedAsync(exception);
        }
    }
}