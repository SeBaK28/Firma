using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Firma.PortalWWW.Models;
using Firma.PortalWWW.Data;

namespace Firma.PortalWWW.Controllers
{
    
    public class PromotionPackagesController : Controller
    {
        private readonly PortalDbContext _context;

        public PromotionPackagesController(PortalDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.PromotionPackages.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var package = await _context.PromotionPackages.FirstOrDefaultAsync(m => m.Id == id);
            if (package == null) return NotFound();
            return View(package);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,DiscountPercentage,ValidFrom,ValidTo,IsActive")] PromotionPackage package)
        {
            if (ModelState.IsValid)
            {
                _context.Add(package);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(package);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var package = await _context.PromotionPackages.FindAsync(id);
            if (package == null) return NotFound();
            return View(package);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,DiscountPercentage,ValidFrom,ValidTo,IsActive")] PromotionPackage package)
        {
            if (id != package.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(package);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PackageExists(package.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(package);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var package = await _context.PromotionPackages.FirstOrDefaultAsync(m => m.Id == id);
            if (package == null) return NotFound();
            return View(package);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var package = await _context.PromotionPackages.FindAsync(id);
            if (package != null) _context.PromotionPackages.Remove(package);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PackageExists(int id) => _context.PromotionPackages.Any(e => e.Id == id);
    }
}