using Microsoft.AspNetCore.Identity;

namespace WorkoutApp.Models;

public class WorkoutDay
{
    private List<Exercise> Exercises { get; set; } = [];
    
}