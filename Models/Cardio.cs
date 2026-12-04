namespace WorkoutApp.Models;

public class Cardio : Exercise
{
    private int Time;
    private string Intensity = string.Empty;

    public Cardio(string name, string description, string steps, string notes, int time, string intensity) : base(name, description, steps, notes)
    {
        Time = time;
        Intensity = intensity;
    }
    public override Exercise LogExercise()
    {
        return new Cardio("a", "a", "a", "a", 1, "a");
    }
    public override Exercise CreateNewExercise()
    {
        return new Calisthenics("a", "a", "a", "a", 1, 1);
    }
}