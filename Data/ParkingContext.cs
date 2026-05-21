using Microsoft.EntityFrameworkCore;
using smartparking.Models;

namespace smartparking.Data
{
    public class ParkingContext : DbContext
    {
        public ParkingContext(DbContextOptions<ParkingContext> options) : base(options) { }

        public DbSet<ParkingSpot> ParkingSpots { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}
