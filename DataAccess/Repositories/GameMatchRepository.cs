// Implementación
using Microsoft.EntityFrameworkCore;
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess.Repositories
{
    public class GameMatchRepository : IGameMatchRepository
    {
        private readonly AppDbContext _context;

        public GameMatchRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(GameMatch gameMatch)
        {
            await _context.GameMatches.AddAsync(gameMatch);
            await _context.SaveChangesAsync();
        }

        public async Task<List<GameMatch>> GetHistoryByUserIdAsync(int userId)
        {
            // Traemos las partidas donde el usuario fue el Jugador 1 o el Jugador 2
            // Usamos Include para traer también los datos de los usuarios involucrados (para sacar el nombre del rival)
            return await _context.GameMatches
                .Include(m => m.Player1)
                .Include(m => m.Player2)
                .Where(m => m.Player1Id == userId || m.Player2Id == userId)
                .OrderByDescending(m => m.MatchDate) // Las más recientes primero
                .ToListAsync();
        }
    }
}