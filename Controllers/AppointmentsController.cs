using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AppointmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = _db.Appointments.Include(a => a.Pet).ThenInclude(p => p!.Owner).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.Pet!.Name.Contains(search) || a.Veterinarian.Contains(search) || a.Reason.Contains(search));
        var appts = await query.OrderByDescending(a => a.Date).ThenByDescending(a => a.Time)
            .Select(a => new
            {
                a.Id, a.Veterinarian,
                Date = a.Date.ToString("yyyy-MM-dd"),
                Time = a.Time.ToString(@"hh\:mm"),
                a.Reason, a.Status, a.PetId,
                PetName = a.Pet != null ? a.Pet.Name : "",
                OwnerName = a.Pet != null && a.Pet.Owner != null ? a.Pet.Owner.Name : ""
            }).ToListAsync();
        return Ok(appts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var appt = await _db.Appointments.Include(a => a.Pet).ThenInclude(p => p!.Owner).FirstOrDefaultAsync(a => a.Id == id);
        return appt == null ? NotFound() : Ok(appt);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Appointment appt)
    {
        appt.CreatedAt = DateTime.UtcNow;
        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = appt.Id }, appt);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Appointment updated)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt == null) return NotFound();
        appt.PetId = updated.PetId;
        appt.Veterinarian = updated.Veterinarian;
        appt.Date = updated.Date;
        appt.Time = updated.Time;
        appt.Reason = updated.Reason;
        appt.Status = updated.Status;
        await _db.SaveChangesAsync();
        return Ok(appt);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt == null) return NotFound();
        _db.Appointments.Remove(appt);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
