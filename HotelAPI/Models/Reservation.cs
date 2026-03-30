namespace HotelAPI.Models;

public class Reservation
{
    public int ReservationId { get; set; }
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int Adults { get; set; } = 1;
    public int Children { get; set; } = 0;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public string Status { get; set; } = "Confirmed";
    public string? SpecialRequests { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Guest? Guest { get; set; }
    public Room? Room { get; set; }
}
