using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/owners")]
[Authorize]
public class OwnersController : ControllerBase
{
    private readonly AppDbContext _db;
    public OwnersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = _db.Owners.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(o => o.Name.Contains(search) || o.Email.Contains(search) || o.Phone.Contains(search));
        var owners = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        return Ok(owners);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var owner = await _db.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.Id == id);
        return owner == null ? NotFound() : Ok(owner);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Owner owner)
    {
        owner.CreatedAt = DateTime.UtcNow;
        _db.Owners.Add(owner);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = owner.Id }, owner);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Owner updated)
    {
        var owner = await _db.Owners.FindAsync(id);
        if (owner == null) return NotFound();
        owner.Name = updated.Name;
        owner.Phone = updated.Phone;
        owner.Email = updated.Email;
        owner.Address = updated.Address;
        await _db.SaveChangesAsync();
        return Ok(owner);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var owner = await _db.Owners.FindAsync(id);
        if (owner == null) return NotFound();
        _db.Owners.Remove(owner);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
