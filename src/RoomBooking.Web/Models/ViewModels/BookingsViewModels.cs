using System.ComponentModel.DataAnnotations;
using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Domain.Entities;

namespace RoomBooking.Web.Models.ViewModels;

public class CreateBookingViewModel
{
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateOnly DateRome { get; set; }

    [Required]
    public TimeOnly StartTimeRome { get; set; }

    [Required]
    public TimeOnly EndTimeRome { get; set; }
}

public class MyBookingsViewModel
{
    public BookingStatus? SelectedStatus { get; init; }
    public IReadOnlyList<BookingDto> Bookings { get; init; } = Array.Empty<BookingDto>();
}
