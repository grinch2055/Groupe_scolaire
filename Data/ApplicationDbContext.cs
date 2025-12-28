using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EcoleTawhida.Models;

namespace EcoleTawhida.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Filiere> Filieres { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Note>()
                .HasOne(n => n.Module)
                .WithMany(m => m.Notes)
                .HasForeignKey(n => n.ModuleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Etudiant>()
                .HasIndex(e => e.NumInscription)
                .IsUnique();
        }
    }
}
