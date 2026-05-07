using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Firma.PortalWWW.Models;
using Firma.PortalWWW.Data;

namespace Firma.PortalWWW.Controllers
{
    public class GuestProfilesController : Controller
    {
        private readonly PortalDbContext _context;

        public GuestProfilesController(PortalDbContext context)
        {
            _context = context;
        }

        // GET: GuestProfiles
        public async Task<IActionResult> Index()
        {
            return View(await _context.GuestProfiles.ToListAsync());
        }

        // GET: GuestProfiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var guestProfile = await _context.GuestProfiles.FirstOrDefaultAsync(m => m.Id == id);
            if (guestProfile == null) return NotFound();
            return View(guestProfile);
        }

        // GET: GuestProfiles/Create
        public IActionResult Create() => View();

        // POST: GuestProfiles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Email,PhoneNumber,AcceptsMarketing")] GuestProfile guestProfile)
        {
            if (ModelState.IsValid)
            {
                _context.Add(guestProfile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(guestProfile);
        }

        // GET: GuestProfiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var guestProfile = await _context.GuestProfiles.FindAsync(id);
            if (guestProfile == null) return NotFound();
            return View(guestProfile);
        }

        // POST: GuestProfiles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,PhoneNumber,AcceptsMarketing")] GuestProfile guestProfile)
        {
            if (id != guestProfile.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(guestProfile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GuestProfileExists(guestProfile.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(guestProfile);
        }

        // GET: GuestProfiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var guestProfile = await _context.GuestProfiles.FirstOrDefaultAsync(m => m.Id == id);
            if (guestProfile == null) return NotFound();
            return View(guestProfile);
        }

        // POST: GuestProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var guestProfile = await _context.GuestProfiles.FindAsync(id);
            if (guestProfile != null) _context.GuestProfiles.Remove(guestProfile);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GuestProfileExists(int id) => _context.GuestProfiles.Any(e => e.Id == id);
    }
}