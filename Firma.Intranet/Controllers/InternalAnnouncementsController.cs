using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Firma.Intranet.Models;
using Firma.Intranet.Data;

namespace Firma.Intranet.Controllers
{
    public class InternalAnnouncementsController : Controller
    {
        private readonly IntranetDbContext _context;

        public InternalAnnouncementsController(IntranetDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            return View(await _context.InternalAnnouncements.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var announcement = await _context.InternalAnnouncements.FirstOrDefaultAsync(m => m.Id == id);
            if (announcement == null) return NotFound();
            return View(announcement);
        }

        public IActionResult Create()
        {
            ViewData["AuthorEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Content,PublishedAt,AuthorEmployeeId,IsUrgent")] InternalAnnouncement announcement)
        {
            if (ModelState.IsValid)
            {
                _context.Add(announcement);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AuthorEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", announcement.AuthorEmployeeId);
            return View(announcement);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var announcement = await _context.InternalAnnouncements.FindAsync(id);
            if (announcement == null) return NotFound();
            ViewData["AuthorEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", announcement.AuthorEmployeeId);
            return View(announcement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,PublishedAt,AuthorEmployeeId,IsUrgent")] InternalAnnouncement announcement)
        {
            if (id != announcement.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(announcement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnnouncementExists(announcement.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AuthorEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", announcement.AuthorEmployeeId);
            return View(announcement);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var announcement = await _context.InternalAnnouncements.FirstOrDefaultAsync(m => m.Id == id);
            if (announcement == null) return NotFound();
            return View(announcement);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var announcement = await _context.InternalAnnouncements.FindAsync(id);
            if (announcement != null) _context.InternalAnnouncements.Remove(announcement);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AnnouncementExists(int id) => _context.InternalAnnouncements.Any(e => e.Id == id);
    }
}