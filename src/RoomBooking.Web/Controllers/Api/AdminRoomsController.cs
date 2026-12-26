using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Application.Services;
using RoomBooking.Web.Domain.Exceptions;
using RoomBooking.Web.Models.ViewModels;

namespace RoomBooking.Web.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Rooms")]
public class AdminRoomsController : Controller
{
    private readonly IRoomService _roomService;

    public AdminRoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rooms = await _roomService.GetAllAsync(cancellationToken);
        return View("~/Views/Admin/Rooms/Index.cshtml", new AdminRoomListViewModel { Rooms = rooms });
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View("~/Views/Admin/Rooms/Form.cshtml", new AdminRoomFormViewModel { IsActive = true });
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminRoomFormViewModel vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Rooms/Form.cshtml", vm);
        }

        try
        {
            var dto = new CreateRoomDto(vm.Name, vm.Floor, vm.Capacity, vm.HasProjector, vm.HasTv);
            await _roomService.CreateAsync(dto, cancellationToken);
            TempData["SuccessMessage"] = "Room created.";
            return RedirectToAction(nameof(Index));
        }
        catch (BadRequestException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("~/Views/Admin/Rooms/Form.cshtml", vm);
        }
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        try
        {
            var room = await _roomService.GetByIdAsync(id, cancellationToken);
            var vm = new AdminRoomFormViewModel
            {
                Id = room.Id,
                Name = room.Name,
                Floor = room.Floor,
                Capacity = room.Capacity,
                HasProjector = room.HasProjector,
                HasTv = room.HasTv,
                IsActive = room.IsActive
            };

            return View("~/Views/Admin/Rooms/Form.cshtml", vm);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminRoomFormViewModel vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Rooms/Form.cshtml", vm);
        }

        try
        {
            var dto = new UpdateRoomDto(vm.Name, vm.Floor, vm.Capacity, vm.HasProjector, vm.HasTv, vm.IsActive);
            await _roomService.UpdateAsync(id, dto, cancellationToken);
            TempData["SuccessMessage"] = "Room updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BadRequestException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("~/Views/Admin/Rooms/Form.cshtml", vm);
        }
        catch (RoomDeactivationConflictException ex)
        {
            TempData["ErrorMessage"] =
                $"Cannot deactivate room: {ex.FutureActiveBookingsCount} future active booking(s) exist.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost("{id:int}/Deactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _roomService.DeactivateAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Room deactivated.";
        }
        catch (NotFoundException)
        {
            TempData["ErrorMessage"] = "Room not found.";
        }
        catch (RoomDeactivationConflictException ex)
        {
            TempData["ErrorMessage"] =
                $"Cannot deactivate room: {ex.FutureActiveBookingsCount} future active booking(s) exist.";
        }

        return RedirectToAction(nameof(Index));
    }
}
