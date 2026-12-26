namespace RoomBooking.Web.Application.DTOs;

public record RoomDto(
    int Id,
    string Name,
    int Floor,
    int Capacity,
    bool HasProjector,
    bool HasTv,
    bool IsActive,
    DateTime CreatedAtUtc);

public record CreateRoomDto(
    string Name,
    int Floor,
    int Capacity,
    bool HasProjector,
    bool HasTv);

public record UpdateRoomDto(
    string Name,
    int Floor,
    int Capacity,
    bool HasProjector,
    bool HasTv,
    bool IsActive);
