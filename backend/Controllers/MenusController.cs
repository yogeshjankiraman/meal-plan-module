using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MealPlan.Data;
using MealPlan.DTOs;

namespace MealPlan.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenusController : ControllerBase
{
    private readonly AppDbContext _context;

    public MenusController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<WeeklyMenuDto>> GetWeeklyMenu()
    {
        var today = DateTime.UtcNow.Date;
        var dayOfWeek = (int)today.DayOfWeek;
        var weekStart = today.AddDays(-dayOfWeek);

        var menuItems = await _context.MenuItems
            .Where(m => m.IsActive && m.DayOfWeek >= 0 && m.DayOfWeek <= 6)
            .OrderBy(m => m.DayOfWeek)
            .ThenBy(m => m.MealType)
            .ToListAsync();

        var days = new List<DayMenuDto>();
        var dayNames = new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

        for (int i = 0; i < 7; i++)
        {
            var date = weekStart.AddDays(i);
            var dayItems = menuItems.Where(m => m.DayOfWeek == i).ToList();

            days.Add(new DayMenuDto
            {
                Date = date,
                DayName = dayNames[i],
                Breakfast = dayItems
                    .Where(m => m.MealType == "Breakfast")
                    .Select(m => new MenuItemDto
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Type = m.Type,
                        MealType = m.MealType,
                        DayOfWeek = m.DayOfWeek
                    }).ToList(),
                Lunch = dayItems
                    .Where(m => m.MealType == "Lunch")
                    .Select(m => new MenuItemDto
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Type = m.Type,
                        MealType = m.MealType,
                        DayOfWeek = m.DayOfWeek
                    }).ToList(),
                Dinner = dayItems
                    .Where(m => m.MealType == "Dinner")
                    .Select(m => new MenuItemDto
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Type = m.Type,
                        MealType = m.MealType,
                        DayOfWeek = m.DayOfWeek
                    }).ToList()
            });
        }

        return Ok(new WeeklyMenuDto
        {
            WeekStart = weekStart,
            Days = days
        });
    }

    [HttpGet("plans")]
    public async Task<ActionResult<List<PlanDto>>> GetPlans()
    {
        var plans = await _context.Plans
            .Where(p => p.IsActive)
            .Select(p => new PlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description
            })
            .ToListAsync();

        return Ok(plans);
    }
}
