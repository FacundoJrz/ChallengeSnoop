using ChallengeSnoop.DataAccess.Repositories;
using ChallengeSnoop.Models.Entities;
using ChallengeSnoop.Models.DTOs;

namespace ChallengeSnoop.Logic
{
    public class GameService
    {
        private readonly IGameMatchRepository _matchRepository;
        private readonly IGameStatisticRepository _statsRepository;
        private readonly IUserRepository _userRepository;

        // Inyectamos los repositorios que ya tienes definidos en el proyecto
        public GameService(
            IGameMatchRepository matchRepository,
            IGameStatisticRepository statsRepository,
            IUserRepository userRepository)
        {
            _matchRepository = matchRepository;
            _statsRepository = statsRepository;
            _userRepository = userRepository;
        }

        // Método invocado por el Hub cuando alguien gana o hay empate
        public async Task SaveMatchResultAsync(string matchId, string player1Id, string player2Id, string? winnerId, bool isDraw)
        {
            int p1Id = int.Parse(player1Id);
            int p2Id = int.Parse(player2Id);

            // 1. Guardamos el historial de la partida
            var gameMatch = new GameMatch
            {
                // Asumiendo que tu entidad GameMatch tiene estas propiedades
                Player1Id = p1Id,
                Player2Id = p2Id,
                WinnerId = isDraw ? null : int.Parse(winnerId!),
                MatchDate = DateTime.UtcNow,
                IsDraw = isDraw
            };

            await _matchRepository.AddAsync(gameMatch);

            // 2. Actualizamos las estadísticas de cada jugador
            await UpdatePlayerStatsAsync(p1Id, winnerId != null && int.Parse(winnerId) == p1Id, isDraw);
            await UpdatePlayerStatsAsync(p2Id, winnerId != null && int.Parse(winnerId) == p2Id, isDraw);
        }

        private async Task UpdatePlayerStatsAsync(int userId, bool isWinner, bool isDraw)
        {
            var stats = await _statsRepository.GetByUserIdAsync(userId);

            // Si el usuario es nuevo y no tiene estadísticas, se las creamos
            if (stats == null)
            {
                stats = new GameStatistic { UserId = userId };
                await _statsRepository.AddAsync(stats);
            }

            stats.GamesPlayed++;

            if (isDraw)
            {
                stats.Draws++;
            }
            else if (isWinner)
            {
                stats.Wins++;
            }
            else
            {
                stats.Losses++;
            }

            await _statsRepository.UpdateAsync(stats);
        }

        // Método invocado por el ProfileController para el Dashboard
        public async Task<UserStatsResponse> GetUserStatsAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            var stats = await _statsRepository.GetByUserIdAsync(userId);
            var history = await _matchRepository.GetHistoryByUserIdAsync(userId); // Requiere este método en el repo

            // Mapeamos las entidades al DTO esperado por el frontend
            return new UserStatsResponse
            {
                Username = user?.Name ?? "Unknown",
                Wins = stats?.Wins ?? 0,
                Losses = stats?.Losses ?? 0,
                Draws = stats?.Draws ?? 0,
                MatchHistory = history.Select(h => new MatchHistoryDto
                {
                    // Lógica simple para determinar quién fue el oponente
                    Opponent = h.Player1Id == userId ? h.Player2.Name : h.Player1.Name,
                    Result = h.IsDraw ? "DRAW" : (h.WinnerId == userId ? "WIN" : "LOSS"),
                    Date = h.MatchDate
                }).ToList()
            };
        }
    }
}