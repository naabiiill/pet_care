using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/bills")]
[Authorize]
public class BillsController : ControllerBase
{
    private readonly AppDbContext _db;
    public BillsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = _db.Bills.Include(b => b.Pet).ThenInclude(p => p!.Owner).Include(b => b.Appointment).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.Pet!.Name.Contains(search) || b.Status.Contains(search));
        var bills = await query.OrderByDescending(b => b.BillDate)
            .Select(b => new
            {
                b.Id, b.ConsultationFee, b.TreatmentFee, b.Total, b.Status,
                BillDate = b.BillDate.ToString("yyyy-MM-dd"),
                b.PetId, b.AppointmentId,
                PetName = b.Pet != null ? b.Pet.Name : "",
                OwnerName = b.Pet != null && b.Pet.Owner != null ? b.Pet.Owner.Name : ""
            }).ToListAsync();
        return Ok(bills);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var bill = await _db.Bills.Include(b => b.Pet).ThenInclude(p => p!.Owner).FirstOrDefaultAsync(b => b.Id == id);
        return bill == null ? NotFound() : Ok(bill);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Bill bill)
    {
        bill.Total = bill.ConsultationFee + bill.TreatmentFee;
        bill.CreatedAt = DateTime.UtcNow;
        _db.Bills.Add(bill);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = bill.Id }, bill);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Bill updated)
    {
        var bill = await _db.Bills.FindAsync(id);
        if (bill == null) return NotFound();
        bill.PetId = updated.PetId;
        bill.AppointmentId = updated.AppointmentId;
        bill.ConsultationFee = updated.ConsultationFee;
        bill.TreatmentFee = updated.TreatmentFee;
        bill.Total = updated.ConsultationFee + updated.TreatmentFee;
        bill.Status = updated.Status;
        bill.BillDate = updated.BillDate;
        await _db.SaveChangesAsync();
        return Ok(bill);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var bill = await _db.Bills.FindAsync(id);
        if (bill == null) return NotFound();
        _db.Bills.Remove(bill);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
