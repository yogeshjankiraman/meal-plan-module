using Microsoft.AspNetCore.Mvc;
using MealPlan.DTOs;
using MealPlan.Services;

namespace MealPlan.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookingDto>>> GetAllBookings()
    {
        var bookings = await _bookingService.GetAllBookingsAsync();
        return Ok(bookings);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        var booking = await _bookingService.GetBookingByIdAsync(id);
        if (booking == null)
        {
            return NotFound(new { error = "Booking not found" });
        }
        return Ok(booking);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> CreateBooking([FromBody] CreateBookingDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { errors = ModelState });
        }

        var (booking, error) = await _bookingService.CreateBookingAsync(dto);

        if (error != null)
        {
            if (error.Contains("already exists"))
            {
                return Conflict(new { error });
            }
            return BadRequest(new { error });
        }

        return CreatedAtAction(nameof(GetBooking), new { id = booking!.Id }, booking);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<BookingDto>> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { errors = ModelState });
        }

        var booking = await _bookingService.UpdateBookingStatusAsync(id, dto.Status);

        if (booking == null)
        {
            return NotFound(new { error = "Booking not found" });
        }

        return Ok(booking);
    }
}
