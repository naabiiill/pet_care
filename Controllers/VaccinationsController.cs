using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/vaccinations")]
[Authorize]
public class VaccinationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public VaccinationsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = _db.Vaccinations.Include(v => v.Pet).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(v => v.Pet!.Name.Contains(search) || v.VaccineName.Contains(search));
        var vaccinations = await query.OrderByDescending(v => v.NextDue)
            .Select(v => new
            {
                v.Id, v.VaccineName,
                DateGiven = v.DateGiven.ToString("yyyy-MM-dd"),
                NextDue = v.NextDue.ToString("yyyy-MM-dd"),
                v.Status, v.PetId,
                PetName = v.Pet != null ? v.Pet.Name : ""
            }).ToListAsync();
        return Ok(vaccinations);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var v = await _db.Vaccinations.Include(v => v.Pet).FirstOrDefaultAsync(v => v.Id == id);
        return v == null ? NotFound() : Ok(v);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Vaccination vaccination)
    {
        vaccination.CreatedAt = DateTime.UtcNow;
        _db.Vaccinations.Add(vaccination);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = vaccination.Id }, vaccination);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Vaccination updated)
    {
        var v = await _db.Vaccinations.FindAsync(id);
        if (v == null) return NotFound();
        v.PetId = updated.PetId;
        v.VaccineName = updated.VaccineName;
        v.DateGiven = updated.DateGiven;
        v.NextDue = updated.NextDue;
        v.Status = updated.Status;
        await _db.SaveChangesAsync();
        return Ok(v);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var v = await _db.Vaccinations.FindAsync(id);
        if (v == null) return NotFound();
        _db.Vaccinations.Remove(v);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
