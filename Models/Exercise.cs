namespace WorkoutApp.Models;

public abstract class Exercise
{
    private string Name { get; set; } = string.Empty;
    private string Description { get; set;} = string.Empty;
    private string? Steps { get; set;}
    private string? Notes { get; set;}

    public Exercise(string name, string description, string steps, string notes)
    {
        Name = name;
        Description = description;
        Steps = steps;
        Notes = notes;
    }

    public abstract Exercise LogExercise();
    public abstract Exercise CreateNewExercise();
}