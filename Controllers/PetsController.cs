using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;
using PetCareAPI.Models;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/pets")]
[Authorize]
public class PetsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PetsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? species)
    {
        var query = _db.Pets.Include(p => p.Owner).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Breed.Contains(search));
        if (!string.IsNullOrWhiteSpace(species) && species != "All")
            query = query.Where(p => p.Species == species);
        var pets = await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.Id, p.Name, p.Species, p.Breed, p.Gender,
                DateOfBirth = p.DateOfBirth.HasValue ? p.DateOfBirth.Value.ToString("yyyy-MM-dd") : null,
                p.Weight, p.Color, p.OwnerId,
                OwnerName = p.Owner != null ? p.Owner.Name : ""
            }).ToListAsync();
        return Ok(pets);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pet = await _db.Pets.Include(p => p.Owner).FirstOrDefaultAsync(p => p.Id == id);
        return pet == null ? NotFound() : Ok(pet);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Pet pet)
    {
        pet.CreatedAt = DateTime.UtcNow;
        _db.Pets.Add(pet);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = pet.Id }, pet);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Pet updated)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound();
        pet.Name = updated.Name;
        pet.OwnerId = updated.OwnerId;
        pet.Species = updated.Species;
        pet.Breed = updated.Breed;
        pet.Gender = updated.Gender;
        pet.DateOfBirth = updated.DateOfBirth;
        pet.Weight = updated.Weight;
        pet.Color = updated.Color;
        await _db.SaveChangesAsync();
        return Ok(pet);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound();
        _db.Pets.Remove(pet);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
