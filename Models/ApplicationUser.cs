using Microsoft.AspNetCore.Identity;

namespace WorkoutApp.Models;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;

    public decimal BodyWeight { get; set; }

    public WeekSchedule Schedule { get; set; } = new();
}