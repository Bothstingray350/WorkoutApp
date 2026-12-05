namespace WorkoutApp.Models;

public class WeightLifting : Exercise
{
    private decimal Weight;
    private int Repetitions;

    public WeightLifting(string name, string description, string steps, string notes, decimal weight, int repetitions) : base(name, description, steps, notes)
    {
        Weight = weight;
        Repetitions = repetitions;
    }
    public override Exercise LogExercise()
    {
        return new WeightLifting("a", "a", "a", "a", 1, 1);
    }
    public override Exercise CreateNewExercise()
    {
        return new WeightLifting("a", "a", "a", "a", 1, 1);
    }
}