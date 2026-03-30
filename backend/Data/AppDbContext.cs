using Microsoft.EntityFrameworkCore;
using MealPlan.Models;

namespace MealPlan.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Plan> Plans { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Plan>().HasData(
            new Plan { Id = 1, Name = "Basic Plan", Price = 2000, Description = "Basic meals for everyday", IsActive = true },
            new Plan { Id = 2, Name = "Healthy Plan", Price = 3000, Description = "Nutritious balanced meals", IsActive = true },
            new Plan { Id = 3, Name = "Choice Plan", Price = 4000, Description = "Premium selection with variety", IsActive = true }
        );

        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, Name = "Masala Omelette", Type = "NonVeg", MealType = "Breakfast", DayOfWeek = 0, IsActive = true },
            new MenuItem { Id = 2, Name = "Vegetable Upma", Type = "Veg", MealType = "Breakfast", DayOfWeek = 0, IsActive = true },
            new MenuItem { Id = 3, Name = "Chicken Biryani", Type = "NonVeg", MealType = "Lunch", DayOfWeek = 0, IsActive = true },
            new MenuItem { Id = 4, Name = "Dal Tadka with Rice", Type = "Veg", MealType = "Lunch", DayOfWeek = 0, IsActive = true },
            new MenuItem { Id = 5, Name = "Grilled Fish", Type = "NonVeg", MealType = "Dinner", DayOfWeek = 0, IsActive = true },
            new MenuItem { Id = 6, Name = "Paneer Butter Masala", Type = "Veg", MealType = "Dinner", DayOfWeek = 0, IsActive = true },

            new MenuItem { Id = 7, Name = "Paratha with Curd", Type = "Veg", MealType = "Breakfast", DayOfWeek = 1, IsActive = true },
            new MenuItem { Id = 8, Name = "Egg Bhurji", Type = "NonVeg", MealType = "Breakfast", DayOfWeek = 1, IsActive = true },
            new MenuItem { Id = 9, Name = "Mutton Curry", Type = "NonVeg", MealType = "Lunch", DayOfWeek = 1, IsActive = true },
            new MenuItem { Id = 10, Name = "Chole Bhature", Type = "Veg", MealType = "Lunch", DayOfWeek = 1, IsActive = true },
            new MenuItem { Id = 11, Name = "Chicken Tikka", Type = "NonVeg", MealType = "Dinner", DayOfWeek = 1, IsActive = true },
            new MenuItem { Id = 12, Name = "Mix Veg Curry", Type = "Veg", MealType = "Dinner", DayOfWeek = 1, IsActive = true },

            new MenuItem { Id = 13, Name = "Poha", Type = "Veg", MealType = "Breakfast", DayOfWeek = 2, IsActive = true },
            new MenuItem { Id = 14, Name = "Chicken Sandwich", Type = "NonVeg", MealType = "Breakfast", DayOfWeek = 2, IsActive = true },
            new MenuItem { Id = 15, Name = "Paneer Fried Rice", Type = "Veg", MealType = "Lunch", DayOfWeek = 2, IsActive = true },
            new MenuItem { Id = 16, Name = "Butter Chicken", Type = "NonVeg", MealType = "Lunch", DayOfWeek = 2, IsActive = true },
            new MenuItem { Id = 17, Name = "Vegetable Lasagna", Type = "Veg", MealType = "Dinner", DayOfWeek = 2, IsActive = true },
            new MenuItem { Id = 18, Name = "Tandoori Chicken", Type = "NonVeg", MealType = "Dinner", DayOfWeek = 2, IsActive = true },

            new MenuItem { Id = 19, Name = "Aloo Paratha", Type = "Veg", MealType = "Breakfast", DayOfWeek = 3, IsActive = true },
            new MenuItem { Id = 20, Name = "Boiled Eggs", Type = "NonVeg", MealType = "Breakfast", DayOfWeek = 3, IsActive = true },
            new MenuItem { Id = 21, Name = "Rajma Rice", Type = "Veg", MealType = "Lunch", DayOfWeek = 3, IsActive = true },
            new MenuItem { Id = 22, Name = "Fish Curry", Type = "NonVeg", MealType = "Lunch", DayOfWeek = 3, IsActive = true },
            new MenuItem { Id = 23, Name = "Mushroom Risotto", Type = "Veg", MealType = "Dinner", DayOfWeek = 3, IsActive = true },
            new MenuItem { Id = 24, Name = "Chicken Kebab", Type = "NonVeg", MealType = "Dinner", DayOfWeek = 3, IsActive = true },

            new MenuItem { Id = 25, Name = "Idli Sambar", Type = "Veg", MealType = "Breakfast", DayOfWeek = 4, IsActive = true },
            new MenuItem { Id = 26, Name = "Chicken Sausage", Type = "NonVeg", MealType = "Breakfast", DayOfWeek = 4, IsActive = true },
            new MenuItem { Id = 27, Name = "Vegetable Biryani", Type = "Veg", MealType = "Lunch", DayOfWeek = 4, IsActive = true },
            new MenuItem { Id = 28, Name = "Egg Curry", Type = "NonVeg", MealType = "Lunch", DayOfWeek = 4, IsActive = true },
            new MenuItem { Id = 29, Name = "Palak Paneer", Type = "Veg", MealType = "Dinner", DayOfWeek = 4, IsActive = true },
            new MenuItem { Id = 30, Name = "Prawn Curry", Type = "NonVeg", MealType = "Dinner", DayOfWeek = 4, IsActive = true },

            new MenuItem { Id = 31, Name = "Dosa with Chutney", Type = "Veg", MealType = "Breakfast", DayOfWeek = 5, IsActive = true },
            new MenuItem { Id = 32, Name = "Chicken Cutlet", Type = "NonVeg", MealType = "Breakfast", DayOfWeek = 5, IsActive = true },
            new MenuItem { Id = 33, Name = "Paneer Dosa", Type = "Veg", MealType = "Lunch", DayOfWeek = 5, IsActive = true },
            new MenuItem { Id = 34, Name = "Mutton Biryani", Type = "NonVeg", MealType = "Lunch", DayOfWeek = 5, IsActive = true },
            new MenuItem { Id = 35, Name = "Malai Kofta", Type = "Veg", MealType = "Dinner", DayOfWeek = 5, IsActive = true },
            new MenuItem { Id = 36, Name = "Chicken Wings", Type = "NonVeg", MealType = "Dinner", DayOfWeek = 5, IsActive = true },

            new MenuItem { Id = 37, Name = "Bread Omelette", Type = "NonVeg", MealType = "Breakfast", DayOfWeek = 6, IsActive = true },
            new MenuItem { Id = 38, Name = "Vegetable Sandwich", Type = "Veg", MealType = "Breakfast", DayOfWeek = 6, IsActive = true },
            new MenuItem { Id = 39, Name = "Kadhi Pakora", Type = "Veg", MealType = "Lunch", DayOfWeek = 6, IsActive = true },
            new MenuItem { Id = 40, Name = "Chicken Shawarma", Type = "NonVeg", MealType = "Lunch", DayOfWeek = 6, IsActive = true },
            new MenuItem { Id = 41, Name = "Paneer Tikka", Type = "Veg", MealType = "Dinner", DayOfWeek = 6, IsActive = true },
            new MenuItem { Id = 42, Name = "Chicken Alfredo", Type = "NonVeg", MealType = "Dinner", DayOfWeek = 6, IsActive = true }
        );
    }
}
