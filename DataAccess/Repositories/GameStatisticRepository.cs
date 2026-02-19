using ChallengeSnoop.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChallengeSnoop.DataAccess.Repositories;

public class GameStatisticRepository : IGameStatisticRepository
{
    private readonly AppDbContext _context;

    public GameStatisticRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GameStatistic?> GetByUserIdAsync(int userId)
    {
        return await _context.GameStatistics
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task<GameStatistic> CreateAsync(GameStatistic statistic)
    {
        statistic.UpdatedAt = DateTime.UtcNow;
        _context.GameStatistics.Add(statistic);
        await _context.SaveChangesAsync();
        return statistic;
    }

    public async Task<GameStatistic> UpdateAsync(GameStatistic statistic)
    {
        statistic.UpdatedAt = DateTime.UtcNow;
        _context.GameStatistics.Update(statistic);
        await _context.SaveChangesAsync();
        return statistic;
    }
}
