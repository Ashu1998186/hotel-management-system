namespace HotelAPI.DTOs;

public record RoomDto(
    int RoomId, string RoomNumber, string RoomType,
    int FloorNumber, decimal PricePerNight, int MaxOccupancy,
    string Status, string? Description, string? Amenities
);

public record CreateRoomDto(
    string RoomNumber, string RoomType, int FloorNumber,
    decimal PricePerNight, int MaxOccupancy,
    string? Description, string? Amenities
);

public record UpdateRoomStatusDto(string Status);