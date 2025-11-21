using MassageBooking.Api.Domain.Enums;

namespace MassageBooking.Api.Api.DTOs.Appointments
{
    public class AppointmentReadDto
    {
        public int Id { get; set; }

        public int TherapistId { get; set; }
        public string TherapistName { get; set; } = string.Empty;

        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;

        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;

        public DateTime StartDateTimeUtc { get; set; }
        public DateTime EndDateTimeUtc { get; set; }

        public AppointmenStatus Status { get; set; }
        public Channel Channel { get; set; }

        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
