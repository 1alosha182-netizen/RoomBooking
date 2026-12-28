using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Application.Mapping;
using RoomBooking.Web.Application.Time;
using RoomBooking.Web.Data.Repositories;
using RoomBooking.Web.Domain.Entities;
using RoomBooking.Web.Domain.Exceptions;

namespace RoomBooking.Web.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;

    public BookingService(IBookingRepository bookingRepository, IRoomRepository roomRepository)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
    }

    public async Task<BookingDto> GetByIdAsync(int id, string userId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Booking with id {id} was not found.");

        if (!isAdmin && booking.UserId != userId)
        {
            throw new ForbiddenException("You do not have access to this booking.");
        }

        return booking.ToDto();
    }

    public async Task<IReadOnlyList<BookingDto>> GetForRoomAndDayAsync(
        int roomId,
        DateOnly romeDate,
        CancellationToken cancellationToken = default)
    {
        _ = await _roomRepository.GetByIdAsync(roomId, cancellationToken)
            ?? throw new NotFoundException($"Room with id {roomId} was not found.");

        var (dayStartUtc, dayEndUtc) = RomeTimeConverter.GetRomeDayBoundsUtc(romeDate);
        var bookings = await _bookingRepository.GetForRoomAndDayAsync(roomId, dayStartUtc, dayEndUtc, cancellationToken);
        return bookings.Select(b => b.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<BookingDto>> GetMyBookingsAsync(
        string userId,
        BookingStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetByUserAsync(userId, status, cancellationToken);
        return bookings.Select(b => b.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<BookingDto>> GetAllBookingsAsync(
        BookingStatus? status = null,
        int? roomId = null,
        CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetAllAsync(status, roomId, cancellationToken);
        return bookings.Select(b => b.ToDto()).ToList();
    }

    public async Task<BookingDto> CreateAsync(CreateBookingDto dto, string userId, CancellationToken cancellationToken = default)
    {
        var startUtc = DateTime.SpecifyKind(dto.StartTimeUtc, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(dto.EndTimeUtc, DateTimeKind.Utc);
        var nowUtc = DateTime.UtcNow;

        // 1. End time must be after start time.
        if (endUtc <= startUtc)
        {
            throw new BadRequestException("End time must be later than start time.");
        }

        // 2. Cannot book in the past.
        if (startUtc <= nowUtc)
        {
            throw new BadRequestException("Cannot book time in the past.");
        }

        // 3. Duration: 15 minutes .. 4 hours, step 15 minutes (:00, :15, :30, :45).
        var duration = endUtc - startUtc;
        if (duration < TimeSpan.FromMinutes(15) || duration > TimeSpan.FromHours(4))
        {
            throw new BadRequestException("Booking duration must be between 15 minutes and 4 hours.");
        }

        var startRome = RomeTimeConverter.ToRomeTime(startUtc);
        var endRome = RomeTimeConverter.ToRomeTime(endUtc);

        if (startRome.Minute % 15 != 0 || startRome.Second != 0 ||
            endRome.Minute % 15 != 0 || endRome.Second != 0)
        {
            throw new BadRequestException("Start and end time must align to 15-minute intervals.");
        }

        // 4. Working hours: Monday-Friday, 08:00-20:00 (Europe/Rome).
        if (startRome.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ||
            endRome.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            throw new BadRequestException("Bookings are allowed only from Monday to Friday.");
        }

        var workingStart = new TimeSpan(8, 0, 0);
        var workingEnd = new TimeSpan(20, 0, 0);
        if (startRome.TimeOfDay < workingStart || endRome.TimeOfDay > workingEnd)
        {
            throw new BadRequestException("Bookings are allowed only between 08:00 and 20:00 Europe/Rome.");
        }

        // 5. No further than 30 days ahead.
        var maxAllowedUtc = nowUtc.AddDays(30);
        if (startUtc > maxAllowedUtc)
        {
            throw new BadRequestException("Cannot book more than 30 days in advance.");
        }

        // 7. Room must exist and be active.
        var room = await _roomRepository.GetByIdAsync(dto.RoomId, cancellationToken)
            ?? throw new NotFoundException($"Room with id {dto.RoomId} was not found.");

        if (!room.IsActive)
        {
            throw new BadRequestException("Cannot book an inactive room.");
        }

        // 6. No overlap with active bookings in the same room.
        if (await _bookingRepository.HasRoomOverlapAsync(dto.RoomId, startUtc, endUtc, cancellationToken: cancellationToken))
        {
            throw new ConflictException("The selected time slot overlaps with an existing booking in this room.");
        }

        // 8. User cannot be in two rooms at the same time.
        if (await _bookingRepository.HasUserOverlapAsync(userId, startUtc, endUtc, cancellationToken: cancellationToken))
        {
            throw new ConflictException("You already have an overlapping active booking in another room.");
        }

        var booking = dto.ToEntity(userId);
        booking.StartTime = startUtc;
        booking.EndTime = endUtc;

        await _bookingRepository.AddAsync(booking, cancellationToken);
        await _bookingRepository.SaveChangesAsync(cancellationToken);

        var saved = await _bookingRepository.GetByIdAsync(booking.Id, cancellationToken) ?? booking;
        return saved.ToDto();
    }

    public async Task CancelAsync(int id, string userId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Booking with id {id} was not found.");

        // 9. Owner or Admin; only active booking that has not started yet.
        if (!isAdmin && booking.UserId != userId)
        {
            throw new ForbiddenException("You can cancel only your own bookings.");
        }

        if (booking.Status != BookingStatus.Active)
        {
            throw new BadRequestException("Only active bookings can be cancelled.");
        }

        if (booking.StartTime <= DateTime.UtcNow)
        {
            throw new BadRequestException("Cannot cancel a booking that has already started.");
        }

        // 10. Soft cancel: keep record, set status and CancelledAt.
        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;

        await _bookingRepository.SaveChangesAsync(cancellationToken);
    }
}
