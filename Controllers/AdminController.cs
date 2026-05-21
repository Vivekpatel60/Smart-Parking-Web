using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartparking.Data;
using smartparking.Models;

namespace smartparking.Controllers
{
    public class AdminController : Controller
    {
        private readonly ParkingContext _context;

        public AdminController(ParkingContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var spots = await _context.ParkingSpots.ToListAsync();
            return View(spots);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ParkingSpot spot)
        {
            if (ModelState.IsValid)
            {
                _context.ParkingSpots.Add(spot);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(spot);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);
            if (spot == null) return NotFound();
            return View(spot);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ParkingSpot spot)
        {
            if (ModelState.IsValid)
            {
                _context.Update(spot);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(spot);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);
            if (spot != null)
            {
                _context.ParkingSpots.Remove(spot);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
