using Microsoft.EntityFrameworkCore;
using smartparking.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ParkingContext>(options =>
    options.UseInMemoryDatabase("ParkingDB"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ParkingContext>();
    if (!context.ParkingSpots.Any())
    {
        context.ParkingSpots.AddRange(
            new smartparking.Models.ParkingSpot { SpotNumber = "A1", PricePerHour = 5, IsAvailable = true },
            new smartparking.Models.ParkingSpot { SpotNumber = "A2", PricePerHour = 5, IsAvailable = true },
            new smartparking.Models.ParkingSpot { SpotNumber = "B1", PricePerHour = 7, IsAvailable = true }
        );
        context.SaveChanges();
    }
}

app.Run();
