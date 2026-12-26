using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Data.Repositories;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Room>> GetActiveAsync(
        int? minCapacity = null,
        int? floor = null,
        bool? hasProjector = null,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, int? excludeRoomId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Room room, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
