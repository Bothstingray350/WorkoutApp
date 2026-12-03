using Microsoft.AspNetCore.Identity;

namespace WorkoutApp.Models;

public abstract class Exercise
{
    private required string Name { get; set; }
    private required string Description { get; set;}
    private string? Steps { get; set;}
    private string? Notes { get; set;}
    public Excercise(string name, string description, string steps, string notes)
    {
        Name = name;
        Description = description;
        Steps = steps;
        Notes = notes;
    }
}