using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Application.Services;
using RoomBooking.Web.Application.Time;
using RoomBooking.Web.Domain.Entities;
using RoomBooking.Web.Domain.Exceptions;
using RoomBooking.Web.Models.ViewModels;

namespace RoomBooking.Web.Controllers.Mvc;

[Authorize]
[Route("[controller]/[action]")]
public class BookingsController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IRoomService _roomService;

    public BookingsController(IBookingService bookingService, IRoomService roomService)
    {
        _bookingService = bookingService;
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<IActionResult> My(BookingStatus? status, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID is missing.");

        var bookings = await _bookingService.GetMyBookingsAsync(userId, status, cancellationToken);

        var vm = new MyBookingsViewModel
        {
            Bookings = bookings,
            SelectedStatus = status
        };

        return View(vm);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> All(BookingStatus? status, int? roomId, CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetAllBookingsAsync(status, roomId, cancellationToken);

        ViewData["SelectedStatus"] = status;
        ViewData["SelectedRoomId"] = roomId;

        return View(bookings);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int roomId, DateOnly? date, CancellationToken cancellationToken)
    {
        try
        {
            var room = await _roomService.GetByIdAsync(roomId, cancellationToken);
            if (!room.IsActive)
            {
                TempData["ErrorMessage"] = "This room is currently inactive.";
                return RedirectToAction("Index", "Rooms");
            }

            var todayRome = DateOnly.FromDateTime(RomeTimeConverter.ToRomeTime(DateTime.UtcNow));
            var targetDate = date ?? MoveToNextWeekday(todayRome);

            var vm = new CreateBookingViewModel
            {
                RoomId = room.Id,
                RoomName = room.Name,
                DateRome = targetDate,
                StartTimeRome = new TimeOnly(9, 0),
                EndTimeRome = new TimeOnly(10, 0)
            };

            return View(vm);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingViewModel vm, CancellationToken cancellationToken)
    {
        await EnsureRoomNameAsync(vm, cancellationToken);

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID is missing.");

        var startRome = vm.DateRome.ToDateTime(vm.StartTimeRome);
        var endRome = vm.DateRome.ToDateTime(vm.EndTimeRome);

        var startUtc = RomeTimeConverter.RomeToUtc(startRome);
        var endUtc = RomeTimeConverter.RomeToUtc(endRome);

        try
        {
            var dto = new CreateBookingDto(vm.RoomId, vm.Title, vm.Description, startUtc, endUtc);
            await _bookingService.CreateAsync(dto, userId, cancellationToken);

            TempData["SuccessMessage"] = "Booking created.";
            return RedirectToAction(nameof(My));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BadRequestException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
        catch (ConflictException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User ID is missing.");

        var isAdmin = User.IsInRole("Admin");

        try
        {
            await _bookingService.CancelAsync(id, userId, isAdmin, cancellationToken);
            TempData["SuccessMessage"] = "Booking cancelled.";
        }
        catch (NotFoundException)
        {
            TempData["ErrorMessage"] = "Booking not found.";
        }
        catch (ForbiddenException)
        {
            TempData["ErrorMessage"] = "You can only cancel your own bookings.";
        }
        catch (BadRequestException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(My));
    }

    private async Task EnsureRoomNameAsync(CreateBookingViewModel vm, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(vm.RoomName))
        {
            return;
        }

        try
        {
            var room = await _roomService.GetByIdAsync(vm.RoomId, cancellationToken);
            vm.RoomName = room.Name;
        }
        catch (NotFoundException)
        {
        }
    }

    private static DateOnly MoveToNextWeekday(DateOnly date)
    {
        while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            date = date.AddDays(1);
        }

        return date;
    }
}
