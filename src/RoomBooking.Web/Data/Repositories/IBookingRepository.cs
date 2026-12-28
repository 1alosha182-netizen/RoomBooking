using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Data.Repositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetForRoomAndDayAsync(
        int roomId,
        DateTime dayStartUtc,
        DateTime dayEndUtc,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetByUserAsync(
        string userId,
        BookingStatus? status = null,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetAllAsync(
        BookingStatus? status = null,
        int? roomId = null,
        CancellationToken cancellationToken = default);
    Task<int> CountFutureActiveByRoomAsync(
        int roomId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default);
    Task<bool> HasRoomOverlapAsync(
        int roomId,
        DateTime startUtc,
        DateTime endUtc,
        int? excludeBookingId = null,
        CancellationToken cancellationToken = default);
    Task<bool> HasUserOverlapAsync(
        string userId,
        DateTime startUtc,
        DateTime endUtc,
        int? excludeBookingId = null,
        CancellationToken cancellationToken = default);
    Task AddAsync(Booking booking, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
