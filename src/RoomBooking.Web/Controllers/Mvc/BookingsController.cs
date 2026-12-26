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
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Challenge();
        }

        var bookings = await _bookingService.GetMyBookingsAsync(userId, status, cancellationToken);

        var vm = new MyBookingsViewModel
        {
            SelectedStatus = status,
            Bookings = bookings
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int roomId, DateOnly? date, CancellationToken cancellationToken)
    {
        try
        {
            var room = await _roomService.GetByIdAsync(roomId, cancellationToken);
            var todayRome = DateOnly.FromDateTime(RomeTimeConverter.ToRomeTime(DateTime.UtcNow));

            var vm = new CreateBookingViewModel
            {
                RoomId = room.Id,
                RoomName = room.Name,
                DateRome = date ?? todayRome,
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
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            await PopulateRoomNameAsync(vm, cancellationToken);
            return View(vm);
        }

        var startRome = vm.DateRome.ToDateTime(vm.StartTimeRome);
        var endRome = vm.DateRome.ToDateTime(vm.EndTimeRome);

        var dto = new CreateBookingDto(
            vm.RoomId,
            vm.Title,
            vm.Description,
            RomeTimeConverter.RomeToUtc(startRome),
            RomeTimeConverter.RomeToUtc(endRome));

        try
        {
            await _bookingService.CreateAsync(dto, userId, cancellationToken);
            TempData["SuccessMessage"] = "Booking created successfully (Europe/Rome).";
            return RedirectToAction(nameof(My));
        }
        catch (Exception ex) when (ex is BadRequestException or ConflictException or NotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateRoomNameAsync(vm, cancellationToken);
            return View(vm);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Challenge();
        }

        var isAdmin = User.IsInRole("Admin");

        try
        {
            await _bookingService.CancelAsync(id, userId, isAdmin, cancellationToken);
            TempData["SuccessMessage"] = "Booking cancelled.";
        }
        catch (Exception ex) when (ex is BadRequestException or ForbiddenException or NotFoundException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(My));
    }

    private async Task PopulateRoomNameAsync(CreateBookingViewModel vm, CancellationToken cancellationToken)
    {
        try
        {
            var room = await _roomService.GetByIdAsync(vm.RoomId, cancellationToken);
            vm.RoomName = room.Name;
        }
        catch (NotFoundException)
        {
            vm.RoomName = $"Room #{vm.RoomId}";
        }
    }
}
