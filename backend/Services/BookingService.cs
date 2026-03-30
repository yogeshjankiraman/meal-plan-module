using Microsoft.EntityFrameworkCore;
using MealPlan.Data;
using MealPlan.DTOs;
using MealPlan.Models;

namespace MealPlan.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(BookingDto? booking, string? error)> CreateBookingAsync(CreateBookingDto dto)
    {
        if (await PhoneExistsAsync(dto.Phone))
        {
            return (null, "A booking with this phone number already exists");
        }

        var plan = await _context.Plans.FindAsync(dto.PlanId);
        if (plan == null || !plan.IsActive)
        {
            return (null, "Invalid plan selected");
        }

        if (dto.StartDate < DateTime.UtcNow.Date)
        {
            return (null, "Start date must be today or in the future");
        }

        var booking = new Booking
        {
            Name = dto.Name,
            Phone = dto.Phone,
            PlanId = dto.PlanId,
            StartDate = dto.StartDate,
            MealPreference = dto.MealPreference,
            Status = "Active",
            TotalPrice = plan.Price,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var bookingDto = new BookingDto
        {
            Id = booking.Id,
            Name = booking.Name,
            Phone = booking.Phone,
            PlanId = booking.PlanId,
            PlanName = plan.Name,
            PlanPrice = plan.Price,
            StartDate = booking.StartDate,
            MealPreference = booking.MealPreference,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt
        };

        return (bookingDto, null);
    }

    public async Task<List<BookingDto>> GetAllBookingsAsync()
    {
        return await _context.Bookings
            .Include(b => b.Plan)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookingDto
            {
                Id = b.Id,
                Name = b.Name,
                Phone = b.Phone,
                PlanId = b.PlanId,
                PlanName = b.Plan!.Name,
                PlanPrice = b.Plan.Price,
                StartDate = b.StartDate,
                MealPreference = b.MealPreference,
                Status = b.Status,
                TotalPrice = b.TotalPrice,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<BookingDto?> GetBookingByIdAsync(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Plan)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        return new BookingDto
        {
            Id = booking.Id,
            Name = booking.Name,
            Phone = booking.Phone,
            PlanId = booking.PlanId,
            PlanName = booking.Plan!.Name,
            PlanPrice = booking.Plan.Price,
            StartDate = booking.StartDate,
            MealPreference = booking.MealPreference,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt
        };
    }

    public async Task<BookingDto?> UpdateBookingStatusAsync(int id, string status)
    {
        var booking = await _context.Bookings
            .Include(b => b.Plan)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        booking.Status = status;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new BookingDto
        {
            Id = booking.Id,
            Name = booking.Name,
            Phone = booking.Phone,
            PlanId = booking.PlanId,
            PlanName = booking.Plan!.Name,
            PlanPrice = booking.Plan.Price,
            StartDate = booking.StartDate,
            MealPreference = booking.MealPreference,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt
        };
    }

    public async Task<bool> PhoneExistsAsync(string phone)
    {
        return await _context.Bookings.AnyAsync(b => b.Phone == phone);
    }
}
