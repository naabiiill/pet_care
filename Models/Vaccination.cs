namespace PetCareAPI.Models;

public class Vaccination
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string VaccineName { get; set; } = string.Empty;
    public DateTime DateGiven { get; set; }
    public DateTime NextDue { get; set; }
    public string Status { get; set; } = "Upcoming"; // Upcoming, Due Soon, Overdue, Completed
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Pet? Pet { get; set; }
}
