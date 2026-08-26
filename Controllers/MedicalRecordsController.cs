using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/medical-records")]
[Authorize]
public class MedicalRecordsController : ControllerBase
{
    private readonly AppDbContext _db;
    public MedicalRecordsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = _db.MedicalRecords.Include(m => m.Pet).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(m => m.Pet!.Name.Contains(search) || m.Diagnosis.Contains(search) || m.Veterinarian.Contains(search));
        var records = await query.OrderByDescending(m => m.VisitDate)
            .Select(m => new
            {
                m.Id,
                VisitDate = m.VisitDate.ToString("yyyy-MM-dd"),
                m.Veterinarian, m.Diagnosis, m.Treatment, m.Notes, m.PetId,
                PetName = m.Pet != null ? m.Pet.Name : ""
            }).ToListAsync();
        return Ok(records);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var record = await _db.MedicalRecords.Include(m => m.Pet).FirstOrDefaultAsync(m => m.Id == id);
        return record == null ? NotFound() : Ok(record);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MedicalRecord record)
    {
        record.CreatedAt = DateTime.UtcNow;
        _db.MedicalRecords.Add(record);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MedicalRecord updated)
    {
        var record = await _db.MedicalRecords.FindAsync(id);
        if (record == null) return NotFound();
        record.PetId = updated.PetId;
        record.VisitDate = updated.VisitDate;
        record.Veterinarian = updated.Veterinarian;
        record.Diagnosis = updated.Diagnosis;
        record.Treatment = updated.Treatment;
        record.Notes = updated.Notes;
        await _db.SaveChangesAsync();
        return Ok(record);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _db.MedicalRecords.FindAsync(id);
        if (record == null) return NotFound();
        _db.MedicalRecords.Remove(record);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
