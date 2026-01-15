namespace TintStudios.Api.DTOs
{
    public class CreateServiceDto
    {
        public string Name { get; set; } = "";
        public decimal BasePrice { get; set; }
        public int EstimatedMinutes { get; set; }
    }
}
