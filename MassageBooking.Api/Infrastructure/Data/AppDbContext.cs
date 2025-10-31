using MassageBooking.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace MassageBooking.Api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Appointment> Appointments { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;
        public DbSet<Therapist> Therapists { get; set; } = null!;
        public DbSet<WorkingHour> WorkingHours { get; set; } = null!;
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Therapist)
                .WithMany(t => t.Appointments)
                .HasForeignKey(a => a.TherapistId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Client)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Service)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<WorkingHour>()
                .HasOne(wh => wh.Therapist)
                .WithMany(t => t.WorkingHours)
                .HasForeignKey(wh => wh.TherapistId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Service>()
                .Property(s => s.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.TherapistId, a.StartDateTime });

            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new {a.ClientId, a.StartDateTime });

            modelBuilder.Entity<WorkingHour>()
                .HasIndex(wh => new { wh.TherapistId, wh.DayOfWeek });

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Phone)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
