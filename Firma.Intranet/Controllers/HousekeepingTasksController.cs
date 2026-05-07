using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Firma.Intranet.Models;
using Firma.Intranet.Data;

namespace Firma.Intranet.Controllers
{
    public class HousekeepingTasksController : Controller
    {
        private readonly IntranetDbContext _context;

        public HousekeepingTasksController(IntranetDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            // Opcjonalne dołączenie danych z tabeli Employees (wymaga relacji nawigacyjnej w modelu)
            return View(await _context.HousekeepingTasks.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var task = await _context.HousekeepingTasks.FirstOrDefaultAsync(m => m.Id == id);
            if (task == null) return NotFound();
            return View(task);
        }

        public IActionResult Create()
        {
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RoomNumber,AssignedEmployeeId,TaskType,Status,CompletedAt")] HousekeepingTask task)
        {
            if (ModelState.IsValid)
            {
                _context.Add(task);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", task.AssignedEmployeeId);
            return View(task);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var task = await _context.HousekeepingTasks.FindAsync(id);
            if (task == null) return NotFound();
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", task.AssignedEmployeeId);
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RoomNumber,AssignedEmployeeId,TaskType,Status,CompletedAt")] HousekeepingTask task)
        {
            if (id != task.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(task);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskExists(task.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", task.AssignedEmployeeId);
            return View(task);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var task = await _context.HousekeepingTasks.FirstOrDefaultAsync(m => m.Id == id);
            if (task == null) return NotFound();
            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.HousekeepingTasks.FindAsync(id);
            if (task != null) _context.HousekeepingTasks.Remove(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TaskExists(int id) => _context.HousekeepingTasks.Any(e => e.Id == id);
    }
}