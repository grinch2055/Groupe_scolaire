using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoleTawhida.Data;
using EcoleTawhida.Models;

namespace EcoleTawhida.Controllers
{
    [Authorize(Roles = "Etudiant")]
    public class EtudiantController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EtudiantController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var etudiant = await _context.Etudiants
                .Include(e => e.User)
                .Include(e => e.Filiere)
                .ThenInclude(f => f.Modules)
                .Include(e => e.Notes)
                .FirstOrDefaultAsync(e => e.UserId == user.Id);

            return View(etudiant);
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var etudiant = await _context.Etudiants
                .Include(e => e.User)
                .Include(e => e.Filiere)
                .FirstOrDefaultAsync(e => e.UserId == user.Id);

            ViewBag.User = user;
            return View(etudiant);
        }

        public async Task<IActionResult> Notes()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var etudiant = await _context.Etudiants
                .Include(e => e.Filiere)
                .Include(e => e.Notes)
                .ThenInclude(n => n.Module)
                .FirstOrDefaultAsync(e => e.UserId == user.Id);

            return View(etudiant);
        }
    }
}
