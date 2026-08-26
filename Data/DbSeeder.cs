using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Only seed if tables are empty
        if (db.Users.Any()) return;

        // Users
        var users = new[]
        {
            new User { Username = "admin", Email = "admin@petcare.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = "Admin", Status = "Active" },
            new User { Username = "dr.johnson", Email = "johnson@petcare.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass123"), Role = "Staff", Status = "Active" },
            new User { Username = "clinic.staff", Email = "staff@petcare.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass123"), Role = "Staff", Status = "Inactive" }
        };
        db.Users.AddRange(users);

        // Owners
        var owner1 = new Owner { Name = "John Smith", Phone = "555-1234", Email = "john@email.com", Address = "123 Main St" };
        var owner2 = new Owner { Name = "Sarah Johnson", Phone = "555-5678", Email = "sarah@email.com", Address = "456 Oak Ave" };
        var owner3 = new Owner { Name = "Michael Brown", Phone = "555-8765", Email = "mike@email.com", Address = "789 Pine Rd" };
        db.Owners.AddRange(owner1, owner2, owner3);

        // Pets
        var pet1 = new Pet { Name = "Buddy", Owner = owner1, Species = "Dog", Breed = "Golden Retriever", Gender = "Male", DateOfBirth = new DateTime(2020, 3, 15), Weight = 25.5m, Color = "Golden" };
        var pet2 = new Pet { Name = "Milo", Owner = owner2, Species = "Cat", Breed = "Persian", Gender = "Male", DateOfBirth = new DateTime(2019, 7, 22), Weight = 4.2m, Color = "White" };
        var pet3 = new Pet { Name = "Charlie", Owner = owner3, Species = "Dog", Breed = "Beagle", Gender = "Male", DateOfBirth = new DateTime(2021, 1, 10), Weight = 12.8m, Color = "Brown" };
        db.Pets.AddRange(pet1, pet2, pet3);

        // Appointments
        var apt1 = new Appointment { Pet = pet1, Veterinarian = "Dr. Anderson", Date = new DateTime(2024, 2, 15), Time = new TimeSpan(10, 0, 0), Reason = "Check-up", Status = "Pending" };
        var apt2 = new Appointment { Pet = pet2, Veterinarian = "Dr. Smith", Date = new DateTime(2024, 2, 16), Time = new TimeSpan(14, 30, 0), Reason = "Vaccination", Status = "Confirmed" };
        var apt3 = new Appointment { Pet = pet3, Veterinarian = "Dr. Anderson", Date = new DateTime(2024, 2, 17), Time = new TimeSpan(9, 0, 0), Reason = "Dental cleaning", Status = "Completed" };
        var apt4 = new Appointment { Pet = pet1, Veterinarian = "Dr. Smith", Date = new DateTime(2024, 2, 20), Time = new TimeSpan(15, 0, 0), Reason = "Follow-up", Status = "Cancelled" };
        db.Appointments.AddRange(apt1, apt2, apt3, apt4);

        // Medical Records
        db.MedicalRecords.AddRange(
            new MedicalRecord { Pet = pet1, VisitDate = new DateTime(2024, 1, 15), Veterinarian = "Dr. Anderson", Diagnosis = "Skin infection", Treatment = "Antibiotics cream", Notes = "Apply twice daily" },
            new MedicalRecord { Pet = pet2, VisitDate = new DateTime(2024, 1, 10), Veterinarian = "Dr. Smith", Diagnosis = "Vaccination", Treatment = "Rabies vaccine", Notes = "Recorded" },
            new MedicalRecord { Pet = pet3, VisitDate = new DateTime(2023, 12, 20), Veterinarian = "Dr. Anderson", Diagnosis = "Digestive issue", Treatment = "Special diet", Notes = "Monitor food intake" }
        );

        // Vaccinations
        db.Vaccinations.AddRange(
            new Vaccination { Pet = pet1, VaccineName = "Rabies", DateGiven = new DateTime(2023, 12, 15), NextDue = new DateTime(2024, 3, 15), Status = "Upcoming" },
            new Vaccination { Pet = pet2, VaccineName = "DHPP", DateGiven = new DateTime(2023, 11, 20), NextDue = new DateTime(2024, 2, 20), Status = "Due Soon" },
            new Vaccination { Pet = pet3, VaccineName = "Bordetella", DateGiven = new DateTime(2023, 10, 5), NextDue = new DateTime(2024, 1, 5), Status = "Overdue" }
        );

        // Bills
        db.Bills.AddRange(
            new Bill { Pet = pet1, Appointment = apt1, ConsultationFee = 50.00m, TreatmentFee = 120.00m, Total = 170.00m, Status = "Paid", BillDate = new DateTime(2024, 1, 15) },
            new Bill { Pet = pet2, Appointment = apt2, ConsultationFee = 45.00m, TreatmentFee = 85.00m, Total = 130.00m, Status = "Unpaid", BillDate = new DateTime(2024, 1, 18) },
            new Bill { Pet = pet3, Appointment = apt3, ConsultationFee = 60.00m, TreatmentFee = 200.00m, Total = 260.00m, Status = "Paid", BillDate = new DateTime(2024, 1, 20) }
        );

        db.SaveChanges();
    }
}
