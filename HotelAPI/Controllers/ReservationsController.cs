using HotelAPI.Data;
using HotelAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly HotelAPI.Data.HotelDbContext _context;

        public ReservationsController(HotelDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL RESERVATIONS
        [HttpGet]
        public async Task<IActionResult> GetReservations()
        {
            var data = await _context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .Select(r => new
                {
                    reservationId = r.ReservationId,
                    guestName = r.Guest.FirstName + " " + r.Guest.LastName,
                    roomNumber = r.Room.RoomNumber,
                    roomType = r.Room.RoomType,
                    checkInDate = r.CheckInDate,
                    checkOutDate = r.CheckOutDate,
                    totalAmount = r.TotalAmount,
                    status = r.Status
                })
                .ToListAsync();

            return Ok(data);
        }

        // ✅ CHECK-IN
        [HttpPatch("{id}/checkin")]
        public async Task<IActionResult> CheckIn(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null)
                return NotFound("Reservation not found");

            if (reservation.Status != "Confirmed" && reservation.Status != "Reserved")
                return BadRequest("Only confirmed reservations can check-in");

            if (reservation.Room == null)
                return BadRequest("Room not linked");

            // ✅ Update reservation
            reservation.Status = "CheckedIn";

            // ✅ Update room
            reservation.Room.Status = "Occupied";

            await _context.SaveChangesAsync();

            return Ok(new { message = "Checked-In successfully" });
        }

        // ✅ CHECK-OUT
        [HttpPatch("{id}/checkout")]
        public async Task<IActionResult> CheckOut(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null)
                return NotFound("Reservation not found");

            if (reservation.Status != "CheckedIn")
                return BadRequest("Only checked-in guests can checkout");

            if (reservation.Room == null)
                return BadRequest("Room not linked");

            // ✅ Update reservation
            reservation.Status = "CheckedOut";

            // ✅ FREE THE ROOM
            reservation.Room.Status = "Available";

            await _context.SaveChangesAsync();

            return Ok(new { message = "Checked-Out successfully" });
        }

        // ✅ OPTIONAL: CREATE RESERVATION
        [HttpPost]
        public async Task<IActionResult> CreateReservation(Reservation model)
        {
            var room = await _context.Rooms.FindAsync(model.RoomId);

            if (room == null)
                return BadRequest("Room not found");

            if (room.Status != "Available")
                return BadRequest("Room is not available");

            model.Status = "Confirmed";
            model.CreatedAt = DateTime.Now;

            _context.Reservations.Add(model);

            // Mark room reserved
            room.Status = "Reserved";

            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // ✅ OPTIONAL: DELETE RESERVATION
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);

            if (reservation == null)
                return NotFound();

            _context.Reservations.Remove(reservation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Deleted successfully" });
        }
    }
}