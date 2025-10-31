using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System;

namespace MassageBooking.Api.Domain.Entities
{
    public class Client
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [StringLength(100)]
        [Required]
        public string? FullName { get; set; }

        [StringLength(11)]
        [Required]
        public string? Phone{ get; set; }
        [StringLength (100)]
        [Required]
        public string? Email { get; set; }
        [StringLength(30)]
        public string? Telegram { get; set; }
        public string? Notes { get; set; }
        [Required]
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();


    }
}
