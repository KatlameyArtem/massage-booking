using System.ComponentModel.DataAnnotations;

namespace MassageBooking.Api.Api.DTOs.Therapists
{
    public class TherapistReadDto
    {
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "Имя должно содержать меньше 100 символов")]
        public string? FullName { get; set; } = string.Empty;
        [StringLength(15, ErrorMessage = "Телефон содержать меньше 15 цифр")]
        public string? Phone { get; set; }
        public string? Specialization { get; set; }
        public bool IsActive { get; set; }
    }
}
