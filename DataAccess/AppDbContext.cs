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

            // Obligamos a EF Core a entender que Player1 es un User y usa Player1Id
            modelBuilder.Entity<GameMatch>()
                .HasOne(m => m.Player1)
                .WithMany() // Le decimos que User no tiene una lista atada a esto
                .HasForeignKey(m => m.Player1Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Lo mismo para Player2
            modelBuilder.Entity<GameMatch>()
                .HasOne(m => m.Player2)
                .WithMany()
                .HasForeignKey(m => m.Player2Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Lo mismo para Winner, pero aclarando que es opcional (puede haber empate)
            modelBuilder.Entity<GameMatch>()
                .HasOne(m => m.Winner)
                .WithMany()
                .HasForeignKey(m => m.WinnerId)
                .IsRequired(false) // <- Clave: Es opcional (nullable)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}