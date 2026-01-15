namespace TintStudios.Api.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";          // e.g., "Ceramic Tint"
        public decimal BasePrice { get; set; }          // e.g., 299.99
        public int EstimatedMinutes { get; set; }       // e.g., 120
        public bool IsActive { get; set; } = true;

        public List<Booking> Bookings { get; set; } = new();
    }
}
