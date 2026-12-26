using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Application.Mapping;
using RoomBooking.Web.Data.Repositories;
using RoomBooking.Web.Domain.Exceptions;

namespace RoomBooking.Web.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;

    public RoomService(IRoomRepository roomRepository, IBookingRepository bookingRepository)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<IReadOnlyList<RoomDto>> GetActiveAsync(
        int? minCapacity = null,
        int? floor = null,
        bool? hasProjector = null,
        CancellationToken cancellationToken = default)
    {
        var rooms = await _roomRepository.GetActiveAsync(minCapacity, floor, hasProjector, cancellationToken);
        return rooms.Select(r => r.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<RoomDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var rooms = await _roomRepository.GetAllAsync(cancellationToken);
        return rooms.Select(r => r.ToDto()).ToList();
    }

    public async Task<RoomDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Room with id {id} was not found.");

        return room.ToDto();
    }

    public async Task<RoomDto> CreateAsync(CreateRoomDto dto, CancellationToken cancellationToken = default)
    {
        if (await _roomRepository.NameExistsAsync(dto.Name, cancellationToken: cancellationToken))
        {
            throw new BadRequestException($"Room with name '{dto.Name.Trim()}' already exists.");
        }

        var room = dto.ToEntity();
        await _roomRepository.AddAsync(room, cancellationToken);
        await _roomRepository.SaveChangesAsync(cancellationToken);

        return room.ToDto();
    }

    public async Task<RoomDto> UpdateAsync(int id, UpdateRoomDto dto, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Room with id {id} was not found.");

        if (await _roomRepository.NameExistsAsync(dto.Name, excludeRoomId: id, cancellationToken: cancellationToken))
        {
            throw new BadRequestException($"Room with name '{dto.Name.Trim()}' already exists.");
        }

        if (!dto.IsActive && room.IsActive)
        {
            await EnsureNoFutureActiveBookingsAsync(id, cancellationToken);
        }

        room.ApplyUpdate(dto);
        await _roomRepository.SaveChangesAsync(cancellationToken);

        return room.ToDto();
    }

    public async Task DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Room with id {id} was not found.");

        await EnsureNoFutureActiveBookingsAsync(id, cancellationToken);

        room.IsActive = false;
        await _roomRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureNoFutureActiveBookingsAsync(int roomId, CancellationToken cancellationToken)
    {
        var count = await _bookingRepository.CountFutureActiveByRoomAsync(roomId, DateTime.UtcNow, cancellationToken);
        if (count > 0)
        {
            throw new RoomDeactivationConflictException(count);
        }
    }
}
