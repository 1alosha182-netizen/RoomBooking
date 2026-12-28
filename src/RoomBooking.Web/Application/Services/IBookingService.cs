using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Application.Services;

public interface IBookingService
{
    Task<BookingDto> GetByIdAsync(int id, string userId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BookingDto>> GetForRoomAndDayAsync(
        int roomId,
        DateOnly romeDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BookingDto>> GetMyBookingsAsync(
        string userId,
        BookingStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BookingDto>> GetAllBookingsAsync(
        BookingStatus? status = null,
        int? roomId = null,
        CancellationToken cancellationToken = default);

    Task<BookingDto> CreateAsync(CreateBookingDto dto, string userId, CancellationToken cancellationToken = default);

    Task CancelAsync(int id, string userId, bool isAdmin, CancellationToken cancellationToken = default);
}
