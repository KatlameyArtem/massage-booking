using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Domain.Entities
{
    public class Therapist
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
        [StringLength(11)]
        public string? Phone {  get; set; }
        [StringLength(100)]
        public string? Specialization { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<WorkingHour> WorkingHours { get; set; } = new List<WorkingHour>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
