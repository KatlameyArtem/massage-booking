using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Api.DTOs.Appointments
{
    public class AppointmentUpdateDTO
    {
        [Required]
        public DateTime StartDateTimeUtc { get; set; }
        public string? Comment { get; set; }

    }
}
