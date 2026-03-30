using MealPlan.DTOs;
using MealPlan.Models;

namespace MealPlan.Services;

public interface IBookingService
{
    Task<(BookingDto? booking, string? error)> CreateBookingAsync(CreateBookingDto dto);
    Task<List<BookingDto>> GetAllBookingsAsync();
    Task<BookingDto?> GetBookingByIdAsync(int id);
    Task<BookingDto?> UpdateBookingStatusAsync(int id, string status);
    Task<bool> PhoneExistsAsync(string phone);
}
