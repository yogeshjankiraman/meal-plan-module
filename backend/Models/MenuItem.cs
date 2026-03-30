using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MealPlan.Models;

[Table("MenuItems")]
public class MenuItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Type { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string MealType { get; set; } = string.Empty;

    [Required]
    public int DayOfWeek { get; set; }

    public bool IsActive { get; set; } = true;
}
