using System.ComponentModel.DataAnnotations;

namespace MealPlan.DTOs;

public class CreateBookingDto
{
    [Required(ErrorMessage = "Name is required")]
    [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Plan is required")]
    [Range(1, 3, ErrorMessage = "Invalid plan selection")]
    public int PlanId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [MaxLength(10)]
    public string? MealPreference { get; set; }
}

public class BookingDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public decimal PlanPrice { get; set; }
    public DateTime StartDate { get; set; }
    public string? MealPreference { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateStatusDto
{
    [Required(ErrorMessage = "Status is required")]
    [RegularExpression("^(Active|Cancelled)$", ErrorMessage = "Status must be 'Active' or 'Cancelled'")]
    public string Status { get; set; } = string.Empty;
}

public class PlanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
