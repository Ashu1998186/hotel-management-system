namespace HotelAPI.Models;

public class Room
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = "";
    public string RoomType { get; set; } = "";
    public int FloorNumber { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxOccupancy { get; set; }
    public string Status { get; set; } = "Available";
    public string? Description { get; set; }
    public string? Amenities { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Reservation>? Reservations { get; set; }
}
