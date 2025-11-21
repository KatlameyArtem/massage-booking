namespace MassageBooking.Api.Api.DTOs.Therapists
{
    public class TherapistUpdateDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Specialization { get; set; }
        public bool IsActive { get; set; }
    }
}
