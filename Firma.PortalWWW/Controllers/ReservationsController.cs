using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Firma.PortalWWW.Models;
using Firma.PortalWWW.Data;

namespace Firma.PortalWWW.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly PortalDbContext _context;

        public ReservationsController(PortalDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            // Pobieramy rezerwacje razem z danymi gościa i kategorii pokoju
            var reservations = _context.Reservations
                .Include(r => r.GuestProfileId) // W pełnym EF dodalibyśmy właściwości nawigacyjne do modeli, tutaj opieramy się na ID
                .ToListAsync(); 
            // Uwaga: Ze względu na to, że w Twoim modelu są tylko ID (bez właściwości nawigacyjnych np. public GuestProfile Guest {get;set;}), 
            // w Index standardowo musielibyśmy zrobić JOIN. Załóżmy podstawowe wyświetlanie.
            return View(await _context.Reservations.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var reservation = await _context.Reservations.FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null) return NotFound();
            return View(reservation);
        }

        public IActionResult Create()
        {
            ViewData["GuestProfileId"] = new SelectList(_context.GuestProfiles, "Id", "LastName");
            ViewData["RoomCategoryId"] = new SelectList(_context.RoomCategories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,GuestProfileId,RoomCategoryId,CheckInDate,CheckOutDate,NumberOfAdults,SpecialRequests")] Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GuestProfileId"] = new SelectList(_context.GuestProfiles, "Id", "LastName", reservation.GuestProfileId);
            ViewData["RoomCategoryId"] = new SelectList(_context.RoomCategories, "Id", "Name", reservation.RoomCategoryId);
            return View(reservation);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();
            
            ViewData["GuestProfileId"] = new SelectList(_context.GuestProfiles, "Id", "LastName", reservation.GuestProfileId);
            ViewData["RoomCategoryId"] = new SelectList(_context.RoomCategories, "Id", "Name", reservation.RoomCategoryId);
            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GuestProfileId,RoomCategoryId,CheckInDate,CheckOutDate,NumberOfAdults,SpecialRequests")] Reservation reservation)
        {
            if (id != reservation.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GuestProfileId"] = new SelectList(_context.GuestProfiles, "Id", "LastName", reservation.GuestProfileId);
            ViewData["RoomCategoryId"] = new SelectList(_context.RoomCategories, "Id", "Name", reservation.RoomCategoryId);
            return View(reservation);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var reservation = await _context.Reservations.FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null) return NotFound();
            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null) _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id) => _context.Reservations.Any(e => e.Id == id);
    }
}