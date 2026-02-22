// Interfaz
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
    }
}