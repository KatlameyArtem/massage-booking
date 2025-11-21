namespace MassageBooking.Api.Api.DTOs.Clients
{
    public class ClientUpdateDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telegram { get; set; }
        public string? Notes { get; set; }
        public DateTime? CreatedAt { get; set; }

    }
}
