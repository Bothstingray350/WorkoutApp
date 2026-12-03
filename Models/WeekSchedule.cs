using Microsoft.AspNetCore.Identity;

namespace WorkoutApp.Models;

public class WeekSchedule
{
    private List<WorkoutDay> WorkoutDays { get; set; } = [];
    
}