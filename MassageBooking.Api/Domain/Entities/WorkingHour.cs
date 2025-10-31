using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Domain.Entities
{
    public class WorkingHour
    {
        public int Id { get; set; }
        public int TherapistId { get; set; }
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public TimeOnly StartTime { get; set; }
        [Required]
        public TimeOnly EndTime { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public Therapist Therapist { get; set; } = null!;
    }
}
