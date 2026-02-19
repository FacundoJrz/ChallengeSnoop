using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess.Repositories;

public interface IGameStatisticRepository
{
    Task<GameStatistic?> GetByUserIdAsync(int userId);
    Task<GameStatistic> CreateAsync(GameStatistic statistic);
    Task<GameStatistic> UpdateAsync(GameStatistic statistic);
}
