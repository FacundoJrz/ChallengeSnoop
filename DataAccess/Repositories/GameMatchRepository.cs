using ChallengeSnoop.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChallengeSnoop.DataAccess.Repositories;

public class GameMatchRepository : IGameMatchRepository
{
    private readonly AppDbContext _context;

    public GameMatchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GameMatch?> GetByIdAsync(int id)
    {
        return await _context.GameMatches
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(g => g.Winner)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<GameMatch> CreateAsync(GameMatch gameMatch)
    {
        gameMatch.CreatedAt = DateTime.UtcNow;
        _context.GameMatches.Add(gameMatch);
        await _context.SaveChangesAsync();
        return gameMatch;
    }

    public async Task<GameMatch> UpdateAsync(GameMatch gameMatch)
    {
        _context.GameMatches.Update(gameMatch);
        await _context.SaveChangesAsync();
        return gameMatch;
    }

    public async Task<List<GameMatch>> GetUserMatchesAsync(int userId, int take = 10)
    {
        return await _context.GameMatches
            .Where(g => (g.Player1Id == userId || g.Player2Id == userId) && g.EndedAt != null)
            .Include(g => g.Player1)
            .Include(g => g.Player2)
            .Include(g => g.Winner)
            .OrderByDescending(g => g.CreatedAt)
            .Take(take)
            .ToListAsync();
    }
}
