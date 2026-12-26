using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Application.Mapping;

public static class RoomMappings
{
    public static RoomDto ToDto(this Room room) => new(
        room.Id,
        room.Name,
        room.Floor,
        room.Capacity,
        room.HasProjector,
        room.HasTv,
        room.IsActive,
        room.CreatedAt);

    public static Room ToEntity(this CreateRoomDto dto) => new()
    {
        Name = dto.Name.Trim(),
        Floor = dto.Floor,
        Capacity = dto.Capacity,
        HasProjector = dto.HasProjector,
        HasTv = dto.HasTv,
        IsActive = true,
        CreatedAt = DateTime.UtcNow
    };

    public static void ApplyUpdate(this Room room, UpdateRoomDto dto)
    {
        room.Name = dto.Name.Trim();
        room.Floor = dto.Floor;
        room.Capacity = dto.Capacity;
        room.HasProjector = dto.HasProjector;
        room.HasTv = dto.HasTv;
        room.IsActive = dto.IsActive;
    }
}
