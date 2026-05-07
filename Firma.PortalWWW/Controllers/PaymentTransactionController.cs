using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Firma.PortalWWW.Models;
using Firma.PortalWWW.Data;

namespace Firma.PortalWWW.Controllers
{
    public class PaymentTransactionsController : Controller
    {
        private readonly PortalDbContext _context;

        public PaymentTransactionsController(PortalDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.PaymentTransactions.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var payment = await _context.PaymentTransactions.FirstOrDefaultAsync(m => m.Id == id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        public IActionResult Create()
        {
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ReservationId,Amount,TransactionDate,PaymentMethod,IsSuccessful")] PaymentTransaction payment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(payment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", payment.ReservationId);
            return View(payment);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var payment = await _context.PaymentTransactions.FindAsync(id);
            if (payment == null) return NotFound();
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", payment.ReservationId);
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ReservationId,Amount,TransactionDate,PaymentMethod,IsSuccessful")] PaymentTransaction payment)
        {
            if (id != payment.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(payment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaymentExists(payment.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReservationId"] = new SelectList(_context.Reservations, "Id", "Id", payment.ReservationId);
            return View(payment);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var payment = await _context.PaymentTransactions.FirstOrDefaultAsync(m => m.Id == id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.PaymentTransactions.FindAsync(id);
            if (payment != null) _context.PaymentTransactions.Remove(payment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaymentExists(int id) => _context.PaymentTransactions.Any(e => e.Id == id);
    }
}