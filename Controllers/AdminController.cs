using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using EcoleTawhida.Data;
using EcoleTawhida.Models;
using EcoleTawhida.ViewModels;

namespace EcoleTawhida.Controllers
{
    [Authorize(Roles = "AdminDirection")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.StudentCount = await _context.Etudiants.CountAsync();
            ViewBag.FiliereCount = await _context.Filieres.CountAsync();
            ViewBag.ModuleCount = await _context.Modules.CountAsync();
            return View();
        }

        // --- FILIERES ---
        public async Task<IActionResult> Filieres()
        {
            return View(await _context.Filieres.ToListAsync());
        }

        public IActionResult CreateFiliere() => View();

        [HttpPost]
        public async Task<IActionResult> CreateFiliere(Filiere filiere)
        {
            if (ModelState.IsValid)
            {
                _context.Add(filiere);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Filieres));
            }
            return View(filiere);
        }
        
        public async Task<IActionResult> DeleteFiliere(int id)
        {
            var filiere = await _context.Filieres.FindAsync(id);
            if (filiere != null)
            {
                _context.Filieres.Remove(filiere);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Filieres));
        }

        // --- MODULES ---
        public async Task<IActionResult> Modules()
        {
            var modules = _context.Modules.Include(m => m.Filiere);
            return View(await modules.ToListAsync());
        }

        public IActionResult CreateModule()
        {
            ViewData["FiliereId"] = new SelectList(_context.Filieres, "Id", "Nom");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateModule(Module module)
        {
            if (ModelState.IsValid)
            {
                _context.Add(module);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Modules));
            }
            ViewData["FiliereId"] = new SelectList(_context.Filieres, "Id", "Nom", module.FiliereId);
            return View(module);
        }
        
        public async Task<IActionResult> DeleteModule(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module != null)
            {
                _context.Modules.Remove(module);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Modules));
        }

        // --- ETUDIANTS ---
        public async Task<IActionResult> Etudiants()
        {
            var students = _context.Etudiants
                .Include(e => e.User)
                .Include(e => e.Filiere);
            return View(await students.ToListAsync());
        }

        public IActionResult CreateEtudiant()
        {
            ViewData["FiliereId"] = new SelectList(_context.Filieres, "Id", "Nom");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEtudiant(CreateEtudiantViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email, Nom = model.Nom, Prenom = model.Prenom, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Etudiant");
                    
                    var etudiant = new Etudiant
                    {
                        UserId = user.Id,
                        FiliereId = model.FiliereId,
                        NumInscription = model.NumInscription,
                        Niveau = model.Niveau,
                        AnneeUniversitaire = model.AnneeUniversitaire,
                        Statut = model.Statut
                    };
                    _context.Add(etudiant);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Etudiants));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            ViewData["FiliereId"] = new SelectList(_context.Filieres, "Id", "Nom", model.FiliereId);
            return View(model);
        }

        public async Task<IActionResult> EditEtudiant(int id)
        {
            var etudiant = await _context.Etudiants
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);
            
            if (etudiant == null) return NotFound();

            var model = new EditEtudiantViewModel
            {
                Id = etudiant.Id,
                Email = etudiant.User.Email,
                Nom = etudiant.User.Nom,
                Prenom = etudiant.User.Prenom,
                FiliereId = etudiant.FiliereId,
                NumInscription = etudiant.NumInscription,
                Niveau = etudiant.Niveau,
                AnneeUniversitaire = etudiant.AnneeUniversitaire,
                Statut = etudiant.Statut
            };

            ViewData["FiliereId"] = new SelectList(_context.Filieres, "Id", "Nom", etudiant.FiliereId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditEtudiant(int id, EditEtudiantViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var etudiant = await _context.Etudiants
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (etudiant == null) return NotFound();

                // Update User Info
                etudiant.User.Email = model.Email;
                etudiant.User.UserName = model.Email;
                etudiant.User.Nom = model.Nom;
                etudiant.User.Prenom = model.Prenom;

                // Update Etudiant Info
                etudiant.FiliereId = model.FiliereId;
                etudiant.NumInscription = model.NumInscription;
                etudiant.Niveau = model.Niveau;
                etudiant.AnneeUniversitaire = model.AnneeUniversitaire;
                etudiant.Statut = model.Statut;

                try
                {
                    await _userManager.UpdateAsync(etudiant.User);
                    _context.Update(etudiant);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Etudiants.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Etudiants));
            }
            ViewData["FiliereId"] = new SelectList(_context.Filieres, "Id", "Nom", model.FiliereId);
            return View(model);
        }

        public async Task<IActionResult> DetailsEtudiant(int id)
        {
            var etudiant = await _context.Etudiants
                .Include(e => e.User)
                .Include(e => e.Filiere)
                .Include(e => e.Notes)
                .ThenInclude(n => n.Module)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (etudiant == null) return NotFound();

            return View(etudiant);
        }
        
        public async Task<IActionResult> DeleteEtudiant(int id)
        {
            var etudiant = await _context.Etudiants.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
            if (etudiant != null)
            {
                // Delete user as well? Usually yes for a simple system.
                var user = etudiant.User;
                _context.Etudiants.Remove(etudiant);
                if(user != null) {
                     await _userManager.DeleteAsync(user);
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Etudiants));
        }
        
        // --- NOTES ---
        public async Task<IActionResult> Notes(int? filiereId, int? moduleId)
        {
            ViewData["FiliereId"] = new SelectList(_context.Filieres, "Id", "Nom", filiereId);
            
            if(filiereId.HasValue)
            {
                 ViewData["ModuleId"] = new SelectList(_context.Modules.Where(m => m.FiliereId == filiereId), "Id", "Nom", moduleId);
            }
            else
            {
                 ViewData["ModuleId"] = new SelectList(Enumerable.Empty<SelectListItem>());
            }

            if(filiereId.HasValue && moduleId.HasValue)
            {
                var etudiants = await _context.Etudiants
                    .Include(e => e.User)
                    .Include(e => e.Notes.Where(n => n.ModuleId == moduleId))
                    .Where(e => e.FiliereId == filiereId)
                    .ToListAsync();
                
                ViewBag.SelectedModuleId = moduleId;
                return View(etudiants);
            }
            return View(new List<Etudiant>());
        }

        [HttpPost]
        public async Task<IActionResult> SaveNote(int etudiantId, int moduleId, double valeur, int absences)
        {
            var note = await _context.Notes.FirstOrDefaultAsync(n => n.EtudiantId == etudiantId && n.ModuleId == moduleId);
            
            // Calculer la note finale : Note Saisie - (Absences * 0.5)
            // On s'assure que la note ne descend pas en dessous de 0
            double noteFinale = valeur - (absences * 0.5);
            if (noteFinale < 0) noteFinale = 0;

            if(note == null)
            {
                note = new Note { EtudiantId = etudiantId, ModuleId = moduleId, Valeur = noteFinale, Absences = absences };
                _context.Add(note);
            }
            else
            {
                note.Valeur = noteFinale;
                note.Absences = absences;
                _context.Update(note);
            }
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
