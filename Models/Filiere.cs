using System.ComponentModel.DataAnnotations;

namespace EcoleTawhida.Models
{
    public class Filiere
    {
        public int Id { get; set; }
        [Required, Display(Name = "Nom de la filière")]
        public string Nom { get; set; } = string.Empty;
        
        public ICollection<Etudiant> Etudiants { get; set; } = new List<Etudiant>();
        public ICollection<Module> Modules { get; set; } = new List<Module>();
    }
}
