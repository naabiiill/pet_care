namespace PetCareAPI.Models;

public class Bill
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public int? AppointmentId { get; set; }
    public decimal ConsultationFee { get; set; }
    public decimal TreatmentFee { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Unpaid"; // Paid, Unpaid
    public DateTime BillDate { get; set; } = DateTime.Today;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Pet? Pet { get; set; }
    public Appointment? Appointment { get; set; }
}
