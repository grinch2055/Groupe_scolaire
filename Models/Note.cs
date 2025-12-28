using System.ComponentModel.DataAnnotations;

namespace EcoleTawhida.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Range(0, 20)]
        public double Valeur { get; set; }

        public int Absences { get; set; }

        public int EtudiantId { get; set; }
        public Etudiant? Etudiant { get; set; }

        public int ModuleId { get; set; }
        public Module? Module { get; set; }
    }
}
