// Implementación
using Microsoft.EntityFrameworkCore;
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess.Repositories
{
    public class GameStatisticRepository : IGameStatisticRepository
    {
        private readonly AppDbContext _context;

        public GameStatisticRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GameStatistic?> GetByUserIdAsync(int userId)
        {
            return await _context.GameStatistics.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task AddAsync(GameStatistic statistic)
        {
            await _context.GameStatistics.AddAsync(statistic);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(GameStatistic statistic)
        {
            // En EF Core, si el objeto fue traído por el DbContext, solo llamar a SaveChanges basta.
            // Update() se usa explícitamente por si acaso la entidad se desvinculó.
            _context.GameStatistics.Update(statistic);
            await _context.SaveChangesAsync();
        }
    }
}