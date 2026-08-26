using Microsoft.EntityFrameworkCore;
using PetCareAPI.Models;

namespace PetCareAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<Pet> Pets { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<MedicalRecord> MedicalRecords { get; set; }
    public DbSet<Vaccination> Vaccinations { get; set; }
    public DbSet<Bill> Bills { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Owner -> Pets (one-to-many)
        modelBuilder.Entity<Pet>()
            .HasOne(p => p.Owner)
            .WithMany(o => o.Pets)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Pet -> Appointments
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Pet)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        // Pet -> MedicalRecords
        modelBuilder.Entity<MedicalRecord>()
            .HasOne(m => m.Pet)
            .WithMany(p => p.MedicalRecords)
            .HasForeignKey(m => m.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        // Pet -> Vaccinations
        modelBuilder.Entity<Vaccination>()
            .HasOne(v => v.Pet)
            .WithMany(p => p.Vaccinations)
            .HasForeignKey(v => v.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        // Pet -> Bills
        modelBuilder.Entity<Bill>()
            .HasOne(b => b.Pet)
            .WithMany(p => p.Bills)
            .HasForeignKey(b => b.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        // Appointment -> Bills
        modelBuilder.Entity<Bill>()
            .HasOne(b => b.Appointment)
            .WithMany(a => a.Bills)
            .HasForeignKey(b => b.AppointmentId)
            .OnDelete(DeleteBehavior.SetNull);

        // Decimal precision
        modelBuilder.Entity<Pet>()
            .Property(p => p.Weight)
            .HasPrecision(8, 2);

        modelBuilder.Entity<Bill>()
            .Property(b => b.ConsultationFee).HasPrecision(10, 2);
        modelBuilder.Entity<Bill>()
            .Property(b => b.TreatmentFee).HasPrecision(10, 2);
        modelBuilder.Entity<Bill>()
            .Property(b => b.Total).HasPrecision(10, 2);
    }
}
