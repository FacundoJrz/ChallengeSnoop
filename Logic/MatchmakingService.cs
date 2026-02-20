using System.Collections.Concurrent;

namespace ChallengeSnoop.Logic
{
    public class MatchmakingService
    {
        // Cola segura para hilos. Guarda a los jugadores que están esperando rival.
        private readonly ConcurrentQueue<WaitingPlayer> _waitingQueue = new();

        // Diccionario para saber quiénes están jugando en cada sala (MatchId).
        private readonly ConcurrentDictionary<string, MatchInfo> _activeMatches = new();

        public string? FindOrCreateMatch(string userId, string connectionId)
        {
            // Intentamos sacar a alguien de la cola de espera
            if (_waitingQueue.TryDequeue(out var opponent))
            {
                // Si hay alguien y no soy yo mismo (por si el front mandó doble click)
                if (opponent.UserId != userId)
                {
                    // ¡Hay partida! Generamos un ID único para la sala
                    var matchId = Guid.NewGuid().ToString();

                    _activeMatches[matchId] = new MatchInfo
                    {
                        Player1Id = opponent.UserId,
                        Player1Connection = opponent.ConnectionId,
                        Player2Id = userId,
                        Player2Connection = connectionId
                    };

                    return matchId; // Retornamos el ID para que el Hub los agrupe
                }
            }

            // Si no había nadie (o era yo mismo), me meto a la cola a esperar
            _waitingQueue.Enqueue(new WaitingPlayer { UserId = userId, ConnectionId = connectionId });
            return null;
        }

        public string GetOpponentConnectionId(string matchId, string myUserId)
        {
            if (_activeMatches.TryGetValue(matchId, out var match))
            {
                return match.Player1Id == myUserId ? match.Player2Connection : match.Player1Connection;
            }
            return string.Empty;
        }

        public string GetOpponentId(string matchId, string myUserId)
        {
            if (_activeMatches.TryGetValue(matchId, out var match))
            {
                return match.Player1Id == myUserId ? match.Player2Id : match.Player1Id;
            }
            return string.Empty;
        }

        public void RemoveFromQueue(string userId)
        {
            // Nota Trainee: Eliminar de una ConcurrentQueue no es directo. 
            // Para mantenerlo simple, si un usuario se desconecta, la próxima vez 
            // que hagamos TryDequeue y falle la conexión en el Hub, lo ignoramos.
        }
    }

    // Clases auxiliares simples para mantener los datos organizados
    public class WaitingPlayer
    {
        public string UserId { get; set; } = string.Empty;
        public string ConnectionId { get; set; } = string.Empty;
    }

    public class MatchInfo
    {
        public string Player1Id { get; set; } = string.Empty;
        public string Player1Connection { get; set; } = string.Empty;
        public string Player2Id { get; set; } = string.Empty;
        public string Player2Connection { get; set; } = string.Empty;
    }
}