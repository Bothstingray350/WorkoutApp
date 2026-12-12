using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkoutApp.Models;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;

    public decimal BodyWeight { get; set; }

    [NotMapped]
    public WeekSchedule Schedule { get; set; } = new();
}