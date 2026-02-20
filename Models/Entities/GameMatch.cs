using System.ComponentModel.DataAnnotations.Schema; // <-- OBLIGATORIO PARA EL FOREIGN KEY

namespace ChallengeSnoop.Models.Entities
{
    public class GameMatch
    {
        public int Id { get; set; }
        public DateTime MatchDate { get; set; }
        public bool IsDraw { get; set; }

        // --- RELACIONES EXPLICITAS ---

        public int Player1Id { get; set; }
        [ForeignKey("Player1Id")] // Le decimos exactamente qué ID usar
        public User Player1 { get; set; }

        public int Player2Id { get; set; }
        [ForeignKey("Player2Id")]
        public User Player2 { get; set; }

        public int? WinnerId { get; set; }
        [ForeignKey("WinnerId")]
        public User? Winner { get; set; }
    }
}