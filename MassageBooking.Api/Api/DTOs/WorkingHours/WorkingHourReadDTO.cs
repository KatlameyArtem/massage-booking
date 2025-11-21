using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Api.DTOs.WorkingHours
{
    public class WorkingHourReadDTO
    {
        public int Id { get; set; }
        public int TherapistId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public bool IsActive { get; set; }
    }
}
