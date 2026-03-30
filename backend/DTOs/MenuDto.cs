namespace MealPlan.DTOs;

public class MenuItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string MealType { get; set; } = string.Empty;
    public int DayOfWeek { get; set; }
}

public class DayMenuDto
{
    public DateTime Date { get; set; }
    public string DayName { get; set; } = string.Empty;
    public List<MenuItemDto> Breakfast { get; set; } = new();
    public List<MenuItemDto> Lunch { get; set; } = new();
    public List<MenuItemDto> Dinner { get; set; } = new();
}

public class WeeklyMenuDto
{
    public DateTime WeekStart { get; set; }
    public List<DayMenuDto> Days { get; set; } = new();
}
