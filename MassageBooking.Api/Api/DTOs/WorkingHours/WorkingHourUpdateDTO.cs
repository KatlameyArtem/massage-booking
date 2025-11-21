using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Api.DTOs.WorkingHours
{
    public class WorkingHourUpdateDTO
    {
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public TimeOnly StartTime { get; set; }
        [Required]
        public TimeOnly EndTime { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
