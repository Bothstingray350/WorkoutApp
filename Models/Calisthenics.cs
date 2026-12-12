namespace WorkoutApp.Models;

public class Calisthenics : Exercise
{
    public decimal Weight {get; set;}
    public int Repetitions {get; set;}

    public Calisthenics(string name, string description, string steps, string notes, decimal weight, int repetitions) : base(name, description, steps, notes)
    {
        Weight = weight;
        Repetitions = repetitions;
    }
    public override Exercise LogExercise()
    {
        return new Calisthenics("a", "a", "a", "a", 1, 1);
    }
    public override Exercise CreateNewExercise()
    {
        return new Calisthenics("a", "a", "a", "a", 1, 1);
    }
    public override string GetExerciseInformation()
    {
        return $"Weight|{Weight}|Repetitions|{Repetitions}";
    }
}