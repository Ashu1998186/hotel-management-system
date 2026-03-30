namespace HotelAPI.DTOs;

public record CreateReservationDto(
    int GuestId, int RoomId,
    DateOnly CheckInDate, DateOnly CheckOutDate,
    int Adults, int Children, string? SpecialRequests
);

public record ReservationDto(
    int ReservationId, int GuestId, string GuestName,
    int RoomId, string RoomNumber, string RoomType,
    DateOnly CheckInDate, DateOnly CheckOutDate,
    decimal TotalAmount, string Status
);