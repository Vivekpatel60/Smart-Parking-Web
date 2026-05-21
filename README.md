# Smart Parking System (ASP.NET Core MVC)

This project is a simple **Smart Parking System** built using **ASP.NET Core MVC** and **Entity Framework Core (In-Memory DB)**.

## Features

### Admin
- View all parking spots
- Add new parking spots
- Edit existing parking spots
- Delete parking spots

### User
- View available parking spots
- Book a parking spot
- View your bookings
- Cancel a booking (releases the spot)

## Tech Stack
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core (InMemory provider)
- Razor views + Bootstrap UI

## Project Structure
- `Program.cs` - app configuration + in-memory seeding
- `Data/ParkingContext.cs` - EF Core context
- `Models/` - `ParkingSpot`, `Booking`
- `Controllers/`
  - `AdminController.cs` - admin CRUD
  - `UserController.cs` - booking flow
- `Views/` - Razor UI

## How to Run

### Prerequisites
- .NET 8 SDK installed

### Steps
```bash
cd "v:/vivek patel/smartparking"
dotnet run --project smartparking.csproj
```

The app uses `Properties/launchSettings.json`.
- Default HTTP URL: `http://localhost:5102`

## Notes
- The project uses an **in-memory database**, so data resets when the app restarts.
- If the port is already in use, stop the previous server (the app will fail with `address already in use`).

## Access Routes
- Home: `/`
- Admin: `/Admin`
- User: `/User`


