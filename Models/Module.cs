using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoleTawhida.Models
{
    public class Module
    {
        public int Id { get; set; }
        [Required, Display(Name = "Nom du module")]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Filière")]
        public int FiliereId { get; set; }
        public Filiere? Filiere { get; set; }

        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
