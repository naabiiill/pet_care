namespace PetCareAPI.Models;

public class MedicalRecord
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public DateTime VisitDate { get; set; }
    public string Veterinarian { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Pet? Pet { get; set; }
}
