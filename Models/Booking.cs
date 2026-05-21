namespace smartparking.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int ParkingSpotId { get; set; }
        public string UserName { get; set; }
        public string VehicleNumber { get; set; }
        public DateTime BookingTime { get; set; }
        public int Hours { get; set; }
        public decimal TotalPrice { get; set; }
        public ParkingSpot ParkingSpot { get; set; }
    }
}
