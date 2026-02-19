using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess.Repositories;

public interface IGameMatchRepository
{
    Task<GameMatch?> GetByIdAsync(int id);
    Task<GameMatch> CreateAsync(GameMatch gameMatch);
    Task<GameMatch> UpdateAsync(GameMatch gameMatch);
    Task<List<GameMatch>> GetUserMatchesAsync(int userId, int take = 10);
}
