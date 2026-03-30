using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelAPI.Data;
using HotelAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace HotelAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class GuestsController : ControllerBase
{
    private readonly HotelDbContext _db;

    public GuestsController(HotelDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var guests = await _db.Guests.ToListAsync();
        return Ok(guests);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var guest = await _db.Guests.FindAsync(id);
        if (guest == null) return NotFound();
        return Ok(guest);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        var guests = await _db.Guests
            .Where(g => g.FirstName.Contains(q) ||
                        g.LastName.Contains(q) ||
                        g.Email.Contains(q) ||
                        g.Phone.Contains(q))
            .ToListAsync();
        return Ok(guests);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guest guest)
    {
        // Check if email already exists
        var existing = await _db.Guests
            .FirstOrDefaultAsync(g => g.Email == guest.Email);
        if (existing != null)
            return BadRequest("A guest with this email already exists.");

        guest.CreatedAt = DateTime.Now;
        _db.Guests.Add(guest);
        await _db.SaveChangesAsync();
        return Ok(guest);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Guest guest)
    {
        var existing = await _db.Guests.FindAsync(id);
        if (existing == null) return NotFound();

        existing.FirstName = guest.FirstName;
        existing.LastName = guest.LastName;
        existing.Email = guest.Email;
        existing.Phone = guest.Phone;
        existing.Address = guest.Address;
        existing.IdType = guest.IdType;
        existing.IdNumber = guest.IdNumber;
        existing.Nationality = guest.Nationality;

        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var guest = await _db.Guests.FindAsync(id);
        if (guest == null) return NotFound();
        _db.Guests.Remove(guest);
        await _db.SaveChangesAsync();
        return Ok();
    }
}