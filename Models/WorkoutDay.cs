namespace WorkoutApp.Models;

public class WorkoutDay
{
    private List<Exercise> Exercises { get; set; } = [];
    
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
}