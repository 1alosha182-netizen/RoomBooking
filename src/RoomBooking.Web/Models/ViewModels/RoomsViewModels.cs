using RoomBooking.Web.Application.DTOs;

namespace RoomBooking.Web.Models.ViewModels;

public class RoomListViewModel
{
    public IReadOnlyList<RoomDto> Rooms { get; init; } = Array.Empty<RoomDto>();
    public int? MinCapacity { get; init; }
    public int? Floor { get; init; }
    public bool? HasProjector { get; init; }
}

public class RoomDetailsViewModel
{
    public required RoomDto Room { get; init; }
    public DateOnly SelectedDateRome { get; init; }
    public IReadOnlyList<BookingDto> Bookings { get; init; } = Array.Empty<BookingDto>();
}
