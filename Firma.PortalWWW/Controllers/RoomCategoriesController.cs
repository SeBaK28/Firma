using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Firma.PortalWWW.Models;
using Firma.PortalWWW.Data;

namespace Firma.PortalWWW.Controllers
{
    public class RoomCategoriesController : Controller
    {
        private readonly PortalDbContext _context;

        public RoomCategoriesController(PortalDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.RoomCategories.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var roomCategory = await _context.RoomCategories.FirstOrDefaultAsync(m => m.Id == id);
            if (roomCategory == null) return NotFound();
            return View(roomCategory);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,BasePricePerNight,MaxGuests")] RoomCategory roomCategory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(roomCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(roomCategory);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var roomCategory = await _context.RoomCategories.FindAsync(id);
            if (roomCategory == null) return NotFound();
            return View(roomCategory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,BasePricePerNight,MaxGuests")] RoomCategory roomCategory)
        {
            if (id != roomCategory.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(roomCategory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RoomCategoryExists(roomCategory.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(roomCategory);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var roomCategory = await _context.RoomCategories.FirstOrDefaultAsync(m => m.Id == id);
            if (roomCategory == null) return NotFound();
            return View(roomCategory);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var roomCategory = await _context.RoomCategories.FindAsync(id);
            if (roomCategory != null) _context.RoomCategories.Remove(roomCategory);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RoomCategoryExists(int id) => _context.RoomCategories.Any(e => e.Id == id);
    }
}