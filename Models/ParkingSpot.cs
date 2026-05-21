namespace smartparking.Models
{
    public class ParkingSpot
    {
        public int Id { get; set; }
        public string SpotNumber { get; set; }
        public decimal PricePerHour { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
