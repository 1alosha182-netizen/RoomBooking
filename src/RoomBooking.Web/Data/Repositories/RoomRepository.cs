using Microsoft.EntityFrameworkCore;
using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Data.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _context;

    public RoomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Rooms
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Room>> GetActiveAsync(
        int? minCapacity = null,
        int? floor = null,
        bool? hasProjector = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Rooms
            .AsNoTracking()
            .Where(r => r.IsActive);

        if (minCapacity.HasValue)
        {
            query = query.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (floor.HasValue)
        {
            query = query.Where(r => r.Floor == floor.Value);
        }

        if (hasProjector.HasValue)
        {
            query = query.Where(r => r.HasProjector == hasProjector.Value);
        }

        return await query
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Rooms
            .AsNoTracking()
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeRoomId = null, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLower();
        return await _context.Rooms
            .AsNoTracking()
            .AnyAsync(
                r => r.Name.ToLower() == normalized && (!excludeRoomId.HasValue || r.Id != excludeRoomId.Value),
                cancellationToken);
    }

    public async Task AddAsync(Room room, CancellationToken cancellationToken = default)
    {
        await _context.Rooms.AddAsync(room, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
