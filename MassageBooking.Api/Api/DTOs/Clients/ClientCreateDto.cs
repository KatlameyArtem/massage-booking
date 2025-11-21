using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Api.DTOs.Clients
{
    public class ClientCreateDto
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required, StringLength(100)]
        public string Phone {  get; set; } = string.Empty ;
        [EmailAddress]
        public string? Email { get; set; }
        public string? Telegram { get; set; }
        [StringLength(500)]
        public string? Notes { get; set; }

    }
}
