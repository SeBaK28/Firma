using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Firma.Intranet.Models;
using Firma.Intranet.Data;

namespace Firma.Intranet.Controllers
{
    public class DailyFinancialReportsController : Controller
    {
        private readonly IntranetDbContext _context;

        public DailyFinancialReportsController(IntranetDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            return View(await _context.DailyFinancialReports.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var report = await _context.DailyFinancialReports.FirstOrDefaultAsync(m => m.Id == id);
            if (report == null) return NotFound();
            return View(report);
        }

        public IActionResult Create()
        {
            ViewData["GeneratedByEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ReportDate,TotalRevenue,CashInRegister,GeneratedByEmployeeId,IsVerified")] DailyFinancialReport report)
        {
            if (ModelState.IsValid)
            {
                _context.Add(report);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GeneratedByEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", report.GeneratedByEmployeeId);
            return View(report);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var report = await _context.DailyFinancialReports.FindAsync(id);
            if (report == null) return NotFound();
            ViewData["GeneratedByEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", report.GeneratedByEmployeeId);
            return View(report);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ReportDate,TotalRevenue,CashInRegister,GeneratedByEmployeeId,IsVerified")] DailyFinancialReport report)
        {
            if (id != report.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(report);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReportExists(report.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GeneratedByEmployeeId"] = new SelectList(_context.Employees, "Id", "LastName", report.GeneratedByEmployeeId);
            return View(report);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var report = await _context.DailyFinancialReports.FirstOrDefaultAsync(m => m.Id == id);
            if (report == null) return NotFound();
            return View(report);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var report = await _context.DailyFinancialReports.FindAsync(id);
            if (report != null) _context.DailyFinancialReports.Remove(report);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReportExists(int id) => _context.DailyFinancialReports.Any(e => e.Id == id);
    }
}