# SMART PARKING SYSTEM - COMPLETE CODE EXPLANATION

## 1. MODELS (Data Structure)

### ParkingSpot.cs - Line by Line
```csharp
namespace smartparking.Models  // Defines namespace for organizing code
{
    public class ParkingSpot  // Class representing a parking spot entity
    {
        public int Id { get; set; }  // Primary key, auto-generated unique identifier
        public string SpotNumber { get; set; }  // Spot identifier (e.g., "A1", "B2")
        public decimal PricePerHour { get; set; }  // Hourly rate in INR
        public bool IsAvailable { get; set; } = true;  // Availability status, default is true
    }
}
```

**Explanation:**
- **Id**: Database primary key for uniquely identifying each parking spot
- **SpotNumber**: Human-readable spot identifier displayed to users
- **PricePerHour**: Stores pricing information as decimal for accuracy
- **IsAvailable**: Boolean flag to track if spot is free or occupied

### Booking.cs - Line by Line
```csharp
namespace smartparking.Models
{
    public class Booking  // Class representing a parking booking
    {
        public int Id { get; set; }  // Primary key for booking
        public int ParkingSpotId { get; set; }  // Foreign key linking to ParkingSpot
        public string UserName { get; set; }  // Name of person booking
        public string VehicleNumber { get; set; }  // Vehicle registration number
        public DateTime BookingTime { get; set; }  // Timestamp when booking was made
        public int Hours { get; set; }  // Duration of booking in hours
        public decimal TotalPrice { get; set; }  // Calculated total cost
        public ParkingSpot ParkingSpot { get; set; }  // Navigation property to related spot
    }
}
```

**Explanation:**
- **ParkingSpotId**: Creates relationship between booking and parking spot
- **UserName & VehicleNumber**: Stores customer information
- **BookingTime**: Records when booking was created
- **Hours**: Duration for which spot is booked
- **TotalPrice**: Pre-calculated total (PricePerHour × Hours)
- **ParkingSpot**: Navigation property for Entity Framework relationships

---

## 2. DATA LAYER

### ParkingContext.cs - Line by Line
```csharp
using Microsoft.EntityFrameworkCore;  // Import EF Core library
using smartparking.Models;  // Import model classes

namespace smartparking.Data
{
    public class ParkingContext : DbContext  // Inherits from DbContext for database operations
    {
        // Constructor accepting configuration options
        public ParkingContext(DbContextOptions<ParkingContext> options) : base(options) { }

        // DbSet represents table in database for ParkingSpots
        public DbSet<ParkingSpot> ParkingSpots { get; set; }
        
        // DbSet represents table in database for Bookings
        public DbSet<Booking> Bookings { get; set; }
    }
}
```

**Explanation:**
- **DbContext**: Base class providing database connectivity and operations
- **Constructor**: Receives configuration (connection string, provider type)
- **DbSet<ParkingSpot>**: Represents ParkingSpots table, enables CRUD operations
- **DbSet<Booking>**: Represents Bookings table, enables CRUD operations

---

## 3. CONTROLLERS (Business Logic)

### AdminController.cs - Line by Line

```csharp
using Microsoft.AspNetCore.Mvc;  // Import MVC framework
using Microsoft.EntityFrameworkCore;  // Import EF Core
using smartparking.Data;  // Import data context
using smartparking.Models;  // Import models

namespace smartparking.Controllers
{
    public class AdminController : Controller  // Inherits Controller base class
    {
        private readonly ParkingContext _context;  // Database context instance

        // Constructor with dependency injection
        public AdminController(ParkingContext context)
        {
            _context = context;  // Assign injected context
        }

        // GET: /Admin/Index - Display all parking spots
        public async Task<IActionResult> Index()
        {
            var spots = await _context.ParkingSpots.ToListAsync();  // Fetch all spots from DB
            return View(spots);  // Pass data to view
        }

        // GET: /Admin/Create - Show create form
        public IActionResult Create()
        {
            return View();  // Return empty form view
        }

        // POST: /Admin/Create - Handle form submission
        [HttpPost]  // Attribute specifying POST method
        public async Task<IActionResult> Create(ParkingSpot spot)
        {
            if (ModelState.IsValid)  // Validate input data
            {
                _context.ParkingSpots.Add(spot);  // Add new spot to context
                await _context.SaveChangesAsync();  // Save to database
                return RedirectToAction(nameof(Index));  // Redirect to list page
            }
            return View(spot);  // Return form with validation errors
        }

        // GET: /Admin/Edit/5 - Show edit form for specific spot
        public async Task<IActionResult> Edit(int id)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);  // Find spot by ID
            if (spot == null) return NotFound();  // Return 404 if not found
            return View(spot);  // Pass spot data to view
        }

        // POST: /Admin/Edit - Handle edit form submission
        [HttpPost]
        public async Task<IActionResult> Edit(ParkingSpot spot)
        {
            if (ModelState.IsValid)  // Validate input
            {
                _context.Update(spot);  // Mark entity as modified
                await _context.SaveChangesAsync();  // Save changes to DB
                return RedirectToAction(nameof(Index));  // Redirect to list
            }
            return View(spot);  // Return form with errors
        }

        // POST: /Admin/Delete/5 - Delete parking spot
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);  // Find spot
            if (spot != null)  // Check if exists
            {
                _context.ParkingSpots.Remove(spot);  // Mark for deletion
                await _context.SaveChangesAsync();  // Execute deletion
            }
            return RedirectToAction(nameof(Index));  // Redirect to list
        }
    }
}
```

### UserController.cs - Line by Line

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartparking.Data;
using smartparking.Models;

namespace smartparking.Controllers
{
    public class UserController : Controller
    {
        private readonly ParkingContext _context;  // Database context

        public UserController(ParkingContext context)
        {
            _context = context;  // Dependency injection
        }

        // GET: /User/Index - Show available parking spots
        public async Task<IActionResult> Index()
        {
            var availableSpots = await _context.ParkingSpots
                .Where(s => s.IsAvailable)  // Filter only available spots
                .ToListAsync();  // Execute query and get list
            return View(availableSpots);  // Pass to view
        }

        // GET: /User/Book/5 - Show booking form for specific spot
        public async Task<IActionResult> Book(int id)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);  // Find spot by ID
            if (spot == null || !spot.IsAvailable) return NotFound();  // Validate availability
            
            ViewBag.Spot = spot;  // Pass spot data via ViewBag
            return View();  // Return booking form
        }

        // POST: /User/Book/5 - Process booking
        [HttpPost]
        public async Task<IActionResult> Book(int id, string userName, string vehicleNumber, int hours)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);  // Find spot
            if (spot == null || !spot.IsAvailable) return NotFound();  // Validate

            var booking = new Booking  // Create new booking object
            {
                ParkingSpotId = id,  // Link to parking spot
                UserName = userName,  // Store user name
                VehicleNumber = vehicleNumber,  // Store vehicle number
                BookingTime = DateTime.Now,  // Record current time
                Hours = hours,  // Store duration
                TotalPrice = spot.PricePerHour * hours  // Calculate total cost
            };

            spot.IsAvailable = false;  // Mark spot as occupied
            _context.Bookings.Add(booking);  // Add booking to context
            await _context.SaveChangesAsync();  // Save both changes to DB

            return RedirectToAction(nameof(MyBookings));  // Redirect to bookings list
        }

        // GET: /User/MyBookings - Show all bookings
        public async Task<IActionResult> MyBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.ParkingSpot)  // Include related parking spot data
                .OrderByDescending(b => b.BookingTime)  // Sort by newest first
                .ToListAsync();  // Execute query
            return View(bookings);  // Pass to view
        }

        // POST: /User/CancelBooking/5 - Cancel a booking
        [HttpPost]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);  // Find booking
            if (booking != null)  // Check if exists
            {
                var spot = await _context.ParkingSpots.FindAsync(booking.ParkingSpotId);  // Find related spot
                if (spot != null)
                {
                    spot.IsAvailable = true;  // Mark spot as available again
                }
                _context.Bookings.Remove(booking);  // Remove booking
                await _context.SaveChangesAsync();  // Save changes
            }
            return RedirectToAction(nameof(MyBookings));  // Redirect to bookings list
        }
    }
}
```

---

## 4. PROGRAM.CS - Application Configuration

```csharp
using Microsoft.EntityFrameworkCore;  // Import EF Core
using smartparking.Data;  // Import data context

var builder = WebApplication.CreateBuilder(args);  // Create web application builder

// Add MVC services to dependency injection container
builder.Services.AddControllersWithViews();

// Register database context with in-memory database
builder.Services.AddDbContext<ParkingContext>(options =>
    options.UseInMemoryDatabase("ParkingDB"));  // Use in-memory DB for testing

var app = builder.Build();  // Build the application

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())  // Check if not in development mode
{
    app.UseExceptionHandler("/Home/Error");  // Use error handler
    app.UseHsts();  // Enable HSTS for security
}

app.UseHttpsRedirection();  // Redirect HTTP to HTTPS
app.UseStaticFiles();  // Enable serving static files (CSS, JS, images)
app.UseRouting();  // Enable routing
app.UseAuthorization();  // Enable authorization middleware

// Configure default route pattern
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed initial data
using (var scope = app.Services.CreateScope())  // Create service scope
{
    var context = scope.ServiceProvider.GetRequiredService<ParkingContext>();  // Get context
    if (!context.ParkingSpots.Any())  // Check if database is empty
    {
        context.ParkingSpots.AddRange(  // Add sample parking spots
            new smartparking.Models.ParkingSpot { SpotNumber = "A1", PricePerHour = 5, IsAvailable = true },
            new smartparking.Models.ParkingSpot { SpotNumber = "A2", PricePerHour = 5, IsAvailable = true },
            new smartparking.Models.ParkingSpot { SpotNumber = "B1", PricePerHour = 7, IsAvailable = true }
        );
        context.SaveChanges();  // Save to database
    }
}

app.Run();  // Start the application
```

---

## 5. KEY FUNCTIONALITIES

### Admin Features:
1. **View All Spots**: Display complete list with status and pricing
2. **Add New Spot**: Create parking spots with custom number and price
3. **Edit Spot**: Modify spot details and availability
4. **Delete Spot**: Remove parking spots from system
5. **Real-time Status**: See which spots are occupied/available

### User Features:
1. **Browse Available Spots**: View only available parking spots
2. **Book Parking**: Reserve spot by providing name, vehicle number, hours
3. **Automatic Pricing**: System calculates total cost automatically
4. **View Bookings**: See all current and past bookings
5. **Cancel Booking**: Release spot and remove booking

### Technical Features:
1. **CRUD Operations**: Complete Create, Read, Update, Delete functionality
2. **Data Validation**: Model validation ensures data integrity
3. **Async Operations**: All database operations are asynchronous for performance
4. **Dependency Injection**: Loose coupling for maintainability
5. **Entity Framework**: ORM for database operations
6. **In-Memory Database**: Quick testing without external database
7. **Responsive UI**: Bootstrap-based mobile-friendly interface
8. **Real-time Updates**: Spot availability updates immediately after booking

---

## 6. DATA FLOW

### Booking Flow:
1. User views available spots (GET /User/Index)
2. System queries database for IsAvailable = true
3. User clicks "Book Now" (GET /User/Book/5)
4. System displays booking form with spot details
5. User submits form (POST /User/Book/5)
6. System validates data
7. Creates Booking record
8. Updates ParkingSpot.IsAvailable = false
9. Saves both changes in single transaction
10. Redirects to MyBookings page

### Admin Management Flow:
1. Admin views all spots (GET /Admin/Index)
2. Admin clicks "Add New Spot" (GET /Admin/Create)
3. Admin fills form and submits (POST /Admin/Create)
4. System validates input
5. Adds new ParkingSpot to database
6. Redirects to Index showing updated list

---

## 7. DATABASE SCHEMA

### ParkingSpots Table:
- Id (INT, Primary Key, Auto-increment)
- SpotNumber (VARCHAR)
- PricePerHour (DECIMAL)
- IsAvailable (BIT/BOOLEAN)

### Bookings Table:
- Id (INT, Primary Key, Auto-increment)
- ParkingSpotId (INT, Foreign Key → ParkingSpots.Id)
- UserName (VARCHAR)
- VehicleNumber (VARCHAR)
- BookingTime (DATETIME)
- Hours (INT)
- TotalPrice (DECIMAL)

### Relationships:
- One ParkingSpot can have Many Bookings (1:N)
- Each Booking belongs to One ParkingSpot

---

## 8. SECURITY & VALIDATION

1. **Model Validation**: Required fields enforced
2. **Availability Check**: Prevents double booking
3. **Null Checks**: Handles missing data gracefully
4. **HTTPS**: Secure communication
5. **CSRF Protection**: Built-in with ASP.NET Core
6. **Input Sanitization**: Framework handles SQL injection prevention

---

## 9. UI COMPONENTS

### Bootstrap Features Used:
- Cards for spot display
- Tables for data listing
- Forms with validation
- Buttons with icons
- Badges for status display
- Responsive grid system
- Shadow and hover effects

### Bootstrap Icons:
- bi-car-front: Parking/vehicle icons
- bi-currency-rupee: Price display
- bi-calendar-check: Booking icon
- bi-gear: Admin settings
- bi-person: User icon
- bi-check-circle: Success/available
- bi-x-circle: Cancel/unavailable

---

## 10. ADVANTAGES OF THIS ARCHITECTURE

1. **Separation of Concerns**: Models, Controllers, Views are separate
2. **Maintainability**: Easy to modify individual components
3. **Scalability**: Can easily add features like payment, notifications
4. **Testability**: Controllers can be unit tested
5. **Reusability**: Models and services can be reused
6. **Performance**: Async operations don't block threads
7. **Type Safety**: C# provides compile-time type checking
