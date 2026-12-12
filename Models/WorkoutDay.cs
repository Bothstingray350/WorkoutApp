namespace WorkoutApp.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class WorkoutDay
{
    public int Id { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }
    public string Name { get; set; } = string.Empty;
    public string MuscleGroups { get; set; } = string.Empty;
    [NotMapped]
    public List<Exercise> Exercises {get;}

    public WorkoutDay()
    {
        Exercises = [];
        Name = "Rest Day";
    }
    public WorkoutDay(List<Exercise> exercises, string name, string muscleGroups)
    {
        Exercises = exercises;
        MuscleGroups = muscleGroups;
        Name = name;
    }
    
    public bool AddExercise(Exercise exercise)
    {
        Exercises.Add(exercise);
        return true;    
    }
    public bool RemoveExercise(int index)
    {
        try
        {
            Exercises.RemoveAt(index);
            return true;
        } 
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine($"Error removing exercise at index {index}");
            return false;
        }
    }
    public int GetExercisesCount()
    {
        return Exercises.Count;
    }
}