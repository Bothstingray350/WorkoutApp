namespace WorkoutApp.Models;

public class WorkoutDayLog
{
    private List<Exercise> Exercises { get; set; }

    public WorkoutDayLog()
    {
        Exercises = [];
    }
    public WorkoutDayLog(List<Exercise> exercises)
    {
        Exercises = exercises;
    }
}