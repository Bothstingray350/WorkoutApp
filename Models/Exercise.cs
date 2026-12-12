namespace WorkoutApp.Models;

public abstract class Exercise
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set;} = string.Empty;
    public string? Steps { get; set;}
    public string? Notes { get; set;}

    public Exercise(string name, string description, string steps, string notes)
    {
        Name = name;
        Description = description;
        Steps = steps;
        Notes = notes;
    }

    public abstract Exercise LogExercise();
    public abstract Exercise CreateNewExercise();
    public abstract string GetExerciseInformation();
}