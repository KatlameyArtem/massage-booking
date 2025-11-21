using System.ComponentModel.DataAnnotations;


namespace MassageBooking.Api.Api.DTOs.Services
{
    public class ServiceCreateDto
    {
        [Required]
        [StringLength(100,ErrorMessage = "Название не должно быть длиннее 100 символов")]
        public string Name { get; set; } = string.Empty;
        [Required]
        [Range(1,int.MaxValue,ErrorMessage ="Длительность должна быть больше 0 минут")]
        public int DurationMinutes { get; set; }
        [Required]
        [Range(0.01, double.MaxValue,ErrorMessage ="Цена должна быть больше 0")]
        public decimal Price { get; set; }
        [Required]
        public bool IsActive { get; set; }

    }
}
