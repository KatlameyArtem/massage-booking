namespace MassageBooking.Api.Api.DTOs.Services
{
    public class ServiceUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }

}
