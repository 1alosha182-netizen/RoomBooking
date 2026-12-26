using RoomBooking.Web.Application.DTOs;

namespace RoomBooking.Web.Application.Services;

public interface IRoomService
{
    Task<IReadOnlyList<RoomDto>> GetActiveAsync(
        int? minCapacity = null,
        int? floor = null,
        bool? hasProjector = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoomDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RoomDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<RoomDto> CreateAsync(CreateRoomDto dto, CancellationToken cancellationToken = default);

    Task<RoomDto> UpdateAsync(int id, UpdateRoomDto dto, CancellationToken cancellationToken = default);

    Task DeactivateAsync(int id, CancellationToken cancellationToken = default);
}
