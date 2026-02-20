using Microsoft.EntityFrameworkCore;
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Estas propiedades representan tus tablas en la base de datos
        public DbSet<User> Users { get; set; }
        public DbSet<GameMatch> GameMatches { get; set; }
        public DbSet<GameStatistic> GameStatistics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones básicas para evitar errores con relaciones de claves foráneas múltiples
            modelBuilder.Entity<GameMatch>()
                .HasOne(m => m.Player1)
                .WithMany()
                .HasForeignKey(m => m.Player1Id)
                .OnDelete(DeleteBehavior.Restrict); // Evita borrado en cascada

            modelBuilder.Entity<GameMatch>()
                .HasOne(m => m.Player2)
                .WithMany()
                .HasForeignKey(m => m.Player2Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}