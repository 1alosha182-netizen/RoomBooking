using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Web.Application.Services;
using RoomBooking.Web.Application.Time;
using RoomBooking.Web.Domain.Exceptions;
using RoomBooking.Web.Models.ViewModels;

namespace RoomBooking.Web.Controllers.Mvc;

[Authorize]
public class RoomsController : Controller
{
    private readonly IRoomService _roomService;
    private readonly IBookingService _bookingService;

    public RoomsController(IRoomService roomService, IBookingService bookingService)
    {
        _roomService = roomService;
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int? minCapacity,
        int? floor,
        bool? hasProjector,
        CancellationToken cancellationToken)
    {
        var rooms = await _roomService.GetActiveAsync(minCapacity, floor, hasProjector, cancellationToken);

        var vm = new RoomListViewModel
        {
            Rooms = rooms,
            MinCapacity = minCapacity,
            Floor = floor,
            HasProjector = hasProjector
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, DateOnly? date, CancellationToken cancellationToken)
    {
        try
        {
            var room = await _roomService.GetByIdAsync(id, cancellationToken);
            var targetDate = date ?? DateOnly.FromDateTime(RomeTimeConverter.ToRomeTime(DateTime.UtcNow));
            var bookings = await _bookingService.GetForRoomAndDayAsync(id, targetDate, cancellationToken);

            var vm = new RoomDetailsViewModel
            {
                Room = room,
                SelectedDateRome = targetDate,
                Bookings = bookings
            };

            return View(vm);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
