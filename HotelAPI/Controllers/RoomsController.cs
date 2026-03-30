using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelAPI.Data;
using HotelAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace HotelAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class RoomsController : ControllerBase
{
    private readonly HotelDbContext _db;

    public RoomsController(HotelDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rooms = await _db.Rooms.ToListAsync();
        return Ok(rooms);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null) return NotFound();
        return Ok(room);
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable()
    {
        var rooms = await _db.Rooms
            .Where(r => r.Status == "Available")
            .ToListAsync();
        return Ok(rooms);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Room room)
    {
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
        return Ok(room);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null) return NotFound();
        room.Status = dto.Status;
        await _db.SaveChangesAsync();
        return Ok(room);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null) return NotFound();
        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();
        return Ok();
    }
}

public class UpdateStatusDto
{
    public string Status { get; set; } = string.Empty;
}