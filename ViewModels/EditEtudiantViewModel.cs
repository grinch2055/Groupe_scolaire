using System.ComponentModel.DataAnnotations;

namespace EcoleTawhida.ViewModels
{
    public class EditEtudiantViewModel
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [Display(Name = "Filière")]
        public int FiliereId { get; set; }

        [Required, Display(Name = "Numéro d'inscription")]
        public string NumInscription { get; set; } = string.Empty;

        [Required, Display(Name = "Niveau")]
        public string Niveau { get; set; } = string.Empty;

        [Required, Display(Name = "Année universitaire")]
        public string AnneeUniversitaire { get; set; } = string.Empty;

        [Display(Name = "Statut")]
        public string Statut { get; set; } = "Actif";
    }
}
