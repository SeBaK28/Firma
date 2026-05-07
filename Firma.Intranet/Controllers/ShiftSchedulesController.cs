using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Firma.Intranet.Models;
using Firma.Intranet.Data;

namespace Firma.Intranet.Controllers
{
    public class ShiftSchedulesController : Controller
    {
        private readonly IntranetDbContext _context;

        public ShiftSchedulesController(IntranetDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            return View(await _context.ShiftSchedules.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var shift = await _context.ShiftSchedules.FirstOrDefaultAsync(m => m.Id == id);
            if (shift == null) return NotFound();
            return View(shift);
        }

        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "LastName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EmployeeId,ShiftDate,StartTime,EndTime,Notes")] ShiftSchedule shift)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shift);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", shift.EmployeeId);
            return View(shift);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var shift = await _context.ShiftSchedules.FindAsync(id);
            if (shift == null) return NotFound();
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", shift.EmployeeId);
            return View(shift);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EmployeeId,ShiftDate,StartTime,EndTime,Notes")] ShiftSchedule shift)
        {
            if (id != shift.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shift);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShiftExists(shift.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", shift.EmployeeId);
            return View(shift);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var shift = await _context.ShiftSchedules.FirstOrDefaultAsync(m => m.Id == id);
            if (shift == null) return NotFound();
            return View(shift);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shift = await _context.ShiftSchedules.FindAsync(id);
            if (shift != null) _context.ShiftSchedules.Remove(shift);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ShiftExists(int id) => _context.ShiftSchedules.Any(e => e.Id == id);
    }
}