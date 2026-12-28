using Microsoft.EntityFrameworkCore;
using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Data.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetForRoomAndDayAsync(
        int roomId,
        DateTime dayStartUtc,
        DateTime dayEndUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Where(b => b.RoomId == roomId
                && b.Status == BookingStatus.Active
                && b.StartTime < dayEndUtc
                && b.EndTime > dayStartUtc)
            .OrderBy(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetByUserAsync(
        string userId,
        BookingStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Where(b => b.UserId == userId);

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        return await query
            .OrderByDescending(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetAllAsync(
        BookingStatus? status = null,
        int? roomId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Include(b => b.User)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        if (roomId.HasValue)
        {
            query = query.Where(b => b.RoomId == roomId.Value);
        }

        return await query
            .OrderByDescending(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountFutureActiveByRoomAsync(
        int roomId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .CountAsync(
                b => b.RoomId == roomId
                    && b.Status == BookingStatus.Active
                    && b.EndTime > nowUtc,
                cancellationToken);
    }

    public async Task<bool> HasRoomOverlapAsync(
        int roomId,
        DateTime startUtc,
        DateTime endUtc,
        int? excludeBookingId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .AnyAsync(
                b => b.RoomId == roomId
                    && b.Status == BookingStatus.Active
                    && (!excludeBookingId.HasValue || b.Id != excludeBookingId.Value)
                    && startUtc < b.EndTime
                    && endUtc > b.StartTime,
                cancellationToken);
    }

    public async Task<bool> HasUserOverlapAsync(
        string userId,
        DateTime startUtc,
        DateTime endUtc,
        int? excludeBookingId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .AnyAsync(
                b => b.UserId == userId
                    && b.Status == BookingStatus.Active
                    && (!excludeBookingId.HasValue || b.Id != excludeBookingId.Value)
                    && startUtc < b.EndTime
                    && endUtc > b.StartTime,
                cancellationToken);
    }

    public async Task AddAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        await _context.Bookings.AddAsync(booking, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
