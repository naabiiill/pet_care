namespace PetCareAPI.Models;

public class Appointment
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string Veterinarian { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Pet? Pet { get; set; }
    public ICollection<Bill> Bills { get; set; } = new List<Bill>();
}
