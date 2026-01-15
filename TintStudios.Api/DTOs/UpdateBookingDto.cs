namespace TintStudios.Api.DTOs
{
    public class UpdateBookingDto
    {
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public string? Notes { get; set; }
    }
}
