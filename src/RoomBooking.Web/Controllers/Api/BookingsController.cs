using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Web.Application.DTOs;
using RoomBooking.Web.Application.Services;
using RoomBooking.Web.Application.Time;
using RoomBooking.Web.Domain.Entities;
using RoomBooking.Web.Domain.Exceptions;

namespace RoomBooking.Web.Controllers.Api;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly IValidator<CreateBookingDto> _createValidator;

    public BookingsController(
        IBookingService bookingService,
        IValidator<CreateBookingDto> createValidator)
    {
        _bookingService = bookingService;
        _createValidator = createValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetByRoom(
        [FromQuery] int roomId,
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        var targetDate = date ?? DateOnly.FromDateTime(
            RomeTimeConverter.ToRomeTime(DateTime.UtcNow));

        var bookings = await _bookingService.GetForRoomAndDayAsync(roomId, targetDate, cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetMy(
        [FromQuery] BookingStatus? status,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var bookings = await _bookingService.GetMyBookingsAsync(userId, status, cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetAll(
        [FromQuery] BookingStatus? status,
        [FromQuery] int? roomId,
        CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetAllBookingsAsync(status, roomId, cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        try
        {
            var booking = await _bookingService.GetByIdAsync(id, userId, IsAdmin(), cancellationToken);
            return Ok(booking);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException)
        {
            return Forbid();
        }
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(
        [FromBody] CreateBookingDto dto,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(validation.ToDictionary());
        }

        try
        {
            var created = await _bookingService.CreateAsync(dto, userId, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        try
        {
            await _bookingService.CancelAsync(id, userId, IsAdmin(), cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenException)
        {
            return Forbid();
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private bool IsAdmin() => User.IsInRole("Admin");
}
