using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelAPI.Data;
using Microsoft.AspNetCore.Authorization;

namespace HotelAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class DashboardController : ControllerBase
{
    private readonly HotelDbContext _db;

    public DashboardController(HotelDbContext db)
    {
        _db = db;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalRooms = await _db.Rooms.CountAsync();

        var occupiedRooms = await _db.Rooms
            .CountAsync(r => r.Status == "Occupied");

        var occupancyRate = totalRooms > 0
            ? (int)Math.Round((double)occupiedRooms / totalRooms * 100)
            : 0;

        var today = DateOnly.FromDateTime(DateTime.Today);

        var checkInsToday = await _db.Reservations
            .CountAsync(r => r.CheckInDate == today);

        var checkOutsToday = await _db.Reservations
            .CountAsync(r => r.CheckOutDate == today);

        var totalGuests = await _db.Guests.CountAsync();

        return Ok(new
        {
            totalRooms,
            occupiedRooms,
            occupancyRate,
            checkInsToday,
            checkOutsToday,
            totalGuests
        });
    }
}