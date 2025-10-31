using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int TherapistId { get; set; }
        public int ClientId { get; set; }
        public int ServiceId { get; set; }
        [Required]
        public DateTime StartDateTime { get; set; }
        [Required]
        public DateTime EndDateTime { get; set; }
        public Enums.AppointmenStatus Status { get; set; }//status
        public Enums.Channel Channel { get; set; } = Enums.Channel.Web;//chanell
        public string? Comment { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Therapist Therapist { get; set; } = null!;
        public Client Client { get; set; } = null!;
        public Service Service { get; set; } = null!;

    }
}
