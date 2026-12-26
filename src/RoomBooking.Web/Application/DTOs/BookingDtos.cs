using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Application.DTOs;

public record BookingDto(
    int Id,
    int RoomId,
    string RoomName,
    string UserId,
    string UserFullName,
    string Title,
    string? Description,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc,
    DateTime StartTimeRome,
    DateTime EndTimeRome,
    BookingStatus Status,
    DateTime CreatedAtUtc,
    DateTime? CancelledAtUtc);

public record CreateBookingDto(
    int RoomId,
    string Title,
    string? Description,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc);
