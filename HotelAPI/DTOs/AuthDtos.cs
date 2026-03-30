namespace HotelAPI.DTOs;

public record LoginDto(string Username, string Password);
public record LoginResponseDto(string Token, string Role, string Username);
public record RegisterDto(string Username, string Email, string Password, string Role);