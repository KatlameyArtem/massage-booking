using System.ComponentModel.DataAnnotations;
using MassageBooking.Api.Domain.Enums;

namespace MassageBooking.Api.Api.DTOs.Appointments
{
    public class AppointmentCreateDto
    {
        [Required]
        public int TherapistId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        [Required]
        public DateTime StartDateTimeUtc { get; set; }

        public string? Comment { get; set; }

        public Channel? Channel { get; set; }
    }
}
