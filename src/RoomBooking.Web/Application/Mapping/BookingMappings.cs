using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Application.Time;
using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Application.Mapping;

public static class BookingMappings
{
    public static BookingDto ToDto(this Booking booking) => new(
        booking.Id,
        booking.RoomId,
        booking.Room?.Name ?? string.Empty,
        booking.UserId,
        booking.User?.FullName ?? string.Empty,
        booking.Title,
        booking.Description,
        booking.StartTime,
        booking.EndTime,
        RomeTimeConverter.ToRomeTime(booking.StartTime),
        RomeTimeConverter.ToRomeTime(booking.EndTime),
        booking.Status,
        booking.CreatedAt,
        booking.CancelledAt);

    public static Booking ToEntity(this CreateBookingDto dto, string userId) => new()
    {
        RoomId = dto.RoomId,
        UserId = userId,
        Title = dto.Title.Trim(),
        Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
        StartTime = DateTime.SpecifyKind(dto.StartTimeUtc, DateTimeKind.Utc),
        EndTime = DateTime.SpecifyKind(dto.EndTimeUtc, DateTimeKind.Utc),
        Status = BookingStatus.Active,
        CreatedAt = DateTime.UtcNow
    };
}
