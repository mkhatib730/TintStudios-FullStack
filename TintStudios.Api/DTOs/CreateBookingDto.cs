namespace TintStudios.Api.Models
{
    public class CreateBookingDto
    {
        public string CustomerName { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public int ServiceId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public string? Notes { get; set; }
    }
}