using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Application.Services;
using RoomBooking.Web.Domain.Exceptions;

namespace RoomBooking.Web.Controllers.Api;

[ApiController]
[Route("api/rooms")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    private readonly IBookingService _bookingService;
    private readonly IValidator<CreateRoomDto> _createValidator;
    private readonly IValidator<UpdateRoomDto> _updateValidator;

    public RoomsController(
        IRoomService roomService,
        IBookingService bookingService,
        IValidator<CreateRoomDto> createValidator,
        IValidator<UpdateRoomDto> updateValidator)
    {
        _roomService = roomService;
        _bookingService = bookingService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoomDto>>> GetActive(
        [FromQuery] int? minCapacity,
        [FromQuery] int? floor,
        [FromQuery] bool? hasProjector,
        CancellationToken cancellationToken)
    {
        var rooms = await _roomService.GetActiveAsync(minCapacity, floor, hasProjector, cancellationToken);
        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var room = await _roomService.GetByIdAsync(id, cancellationToken);
            return Ok(room);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/bookings")]
    public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetBookingsForDay(
        int id,
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        try
        {
            var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var bookings = await _bookingService.GetForRoomAndDayAsync(id, targetDate, cancellationToken);
            return Ok(bookings);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<RoomDto>> Create(
        [FromBody] CreateRoomDto dto,
        CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(validation.ToDictionary());
        }

        try
        {
            var created = await _roomService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<RoomDto>> Update(
        int id,
        [FromBody] UpdateRoomDto dto,
        CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(validation.ToDictionary());
        }

        try
        {
            var updated = await _roomService.UpdateAsync(id, dto, cancellationToken);
            return Ok(updated);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (RoomDeactivationConflictException ex)
        {
            return Conflict(new
            {
                message = ex.Message,
                futureActiveBookingsCount = ex.FutureActiveBookingsCount
            });
        }
    }

    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _roomService.DeactivateAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (RoomDeactivationConflictException ex)
        {
            return Conflict(new
            {
                message = ex.Message,
                futureActiveBookingsCount = ex.FutureActiveBookingsCount
            });
        }
    }
}
