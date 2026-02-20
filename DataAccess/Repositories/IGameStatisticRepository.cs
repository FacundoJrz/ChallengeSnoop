// Interfaz
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess.Repositories
{
    public interface IGameStatisticRepository
    {
        Task<GameStatistic?> GetByUserIdAsync(int userId);
        Task AddAsync(GameStatistic statistic);
        Task UpdateAsync(GameStatistic statistic);
    }
}