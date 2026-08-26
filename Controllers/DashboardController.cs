using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareAPI.Data;

namespace PetCareAPI.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetStats()
    {
        var today = DateTime.Today;

        var totalOwners = await _db.Owners.CountAsync();
        var totalPets = await _db.Pets.CountAsync();
        var todayAppointments = await _db.Appointments.CountAsync(a => a.Date.Date == today);
        var upcomingVaccinations = await _db.Vaccinations.CountAsync(v => v.Status == "Upcoming" || v.Status == "Due Soon");
        var unpaidBills = await _db.Bills.CountAsync(b => b.Status == "Unpaid");

        var recentAppointments = await _db.Appointments
            .Include(a => a.Pet).ThenInclude(p => p!.Owner)
            .OrderByDescending(a => a.Date).ThenByDescending(a => a.Time)
            .Take(5)
            .Select(a => new
            {
                a.Id,
                Date = a.Date.ToString("yyyy-MM-dd"),
                Time = a.Time.ToString(@"hh\:mm"),
                a.Status,
                PetName = a.Pet != null ? a.Pet.Name : "",
                OwnerName = a.Pet != null && a.Pet.Owner != null ? a.Pet.Owner.Name : ""
            }).ToListAsync();

        var upcomingVaccinationList = await _db.Vaccinations
            .Include(v => v.Pet)
            .Where(v => v.Status == "Upcoming" || v.Status == "Due Soon")
            .OrderBy(v => v.NextDue)
            .Take(5)
            .Select(v => new
            {
                v.Id,
                v.VaccineName,
                NextDue = v.NextDue.ToString("yyyy-MM-dd"),
                v.Status,
                PetName = v.Pet != null ? v.Pet.Name : ""
            }).ToListAsync();

        return Ok(new
        {
            totalOwners,
            totalPets,
            todayAppointments,
            upcomingVaccinations,
            unpaidBills,
            recentAppointments,
            upcomingVaccinationList
        });
    }
}
