using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Firma.PortalWWW.Models;
using Firma.PortalWWW.Data;

namespace Firma.PortalWWW.Controllers
{
    public class ContactInquiriesController : Controller
    {
        private readonly PortalDbContext _context;

        public ContactInquiriesController(PortalDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.ContactInquiries.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var inquiry = await _context.ContactInquiries.FirstOrDefaultAsync(m => m.Id == id);
            if (inquiry == null) return NotFound();
            return View(inquiry);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SenderName,SenderEmail,Subject,Message,SentAt,IsResolved")] ContactInquiry inquiry)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inquiry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(inquiry);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var inquiry = await _context.ContactInquiries.FindAsync(id);
            if (inquiry == null) return NotFound();
            return View(inquiry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SenderName,SenderEmail,Subject,Message,SentAt,IsResolved")] ContactInquiry inquiry)
        {
            if (id != inquiry.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inquiry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InquiryExists(inquiry.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(inquiry);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var inquiry = await _context.ContactInquiries.FirstOrDefaultAsync(m => m.Id == id);
            if (inquiry == null) return NotFound();
            return View(inquiry);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inquiry = await _context.ContactInquiries.FindAsync(id);
            if (inquiry != null) _context.ContactInquiries.Remove(inquiry);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InquiryExists(int id) => _context.ContactInquiries.Any(e => e.Id == id);
    }
}