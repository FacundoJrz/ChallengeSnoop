// Interfaz
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess.Repositories
{
    public interface IGameMatchRepository
    {
        Task AddAsync(GameMatch gameMatch);
        Task<List<GameMatch>> GetHistoryByUserIdAsync(int userId);
    }
}