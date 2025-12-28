using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoleTawhida.Models
{
    public class Etudiant
    {
        public int Id { get; set; }
        
        [Display(Name = "Utilisateur")]
        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Display(Name = "Filière")]
        public int FiliereId { get; set; }
        public Filiere? Filiere { get; set; }

        [Required, Display(Name = "Numéro d'inscription")]
        public string NumInscription { get; set; } = string.Empty;

        [Required, Display(Name = "Niveau")]
        public string Niveau { get; set; } = string.Empty;

        [Required, Display(Name = "Année universitaire")]
        public string AnneeUniversitaire { get; set; } = string.Empty;

        [Display(Name = "Statut")]
        public string Statut { get; set; } = "Actif"; // Actif, Suspendu

        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
