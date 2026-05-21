using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartparking.Data;
using smartparking.Models;

namespace smartparking.Controllers
{
    public class UserController : Controller
    {
        private readonly ParkingContext _context;

        public UserController(ParkingContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var availableSpots = await _context.ParkingSpots
                .Where(s => s.IsAvailable)
                .ToListAsync();
            return View(availableSpots);
        }

        public async Task<IActionResult> Book(int id)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);
            if (spot == null || !spot.IsAvailable) return NotFound();
            
            ViewBag.Spot = spot;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Book(int id, string userName, string vehicleNumber, int hours)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);
            if (spot == null || !spot.IsAvailable) return NotFound();

            var booking = new Booking
            {
                ParkingSpotId = id,
                UserName = userName,
                VehicleNumber = vehicleNumber,
                BookingTime = DateTime.Now,
                Hours = hours,
                TotalPrice = spot.PricePerHour * hours
            };

            spot.IsAvailable = false;
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyBookings));
        }

        public async Task<IActionResult> MyBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.ParkingSpot)
                .OrderByDescending(b => b.BookingTime)
                .ToListAsync();
            return View(bookings);
        }

        [HttpPost]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                var spot = await _context.ParkingSpots.FindAsync(booking.ParkingSpotId);
                if (spot != null)
                {
                    spot.IsAvailable = true;
                }
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(MyBookings));
        }
    }
}
