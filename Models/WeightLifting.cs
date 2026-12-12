using System.Security.Cryptography.X509Certificates;

namespace WorkoutApp.Models;

public class WeightLifting : Exercise
{
    public decimal Weight {get; set;}
    public int Repetitions {get; set;}
    public string MuscleGroups {get; set;}

    public WeightLifting(string name, string description, string steps, string notes, decimal weight, int repetitions, string musclegroups) : base(name, description, steps, notes)
    {
        Weight = weight;
        Repetitions = repetitions;
        MuscleGroups = musclegroups;
    }
    public override Exercise LogExercise()
    {
        return new WeightLifting("a", "a", "a", "a", 1, 1, "a");
    }
    public override Exercise CreateNewExercise()
    {
        return new WeightLifting("a", "a", "a", "a", 1, 1, "a");
    }
    public override string GetExerciseInformation()
    {
        return $"Weight|{Weight}|Repetitions|{Repetitions}";
    }
}