namespace WorkoutApp.Models;

public class WorkoutDayLog
{
    public List<Exercise> Exercises { get; set; }
    private DateTime DayModified { get; set; }

    public WorkoutDayLog()
    {
        Exercises = [];
    }
    public WorkoutDayLog(List<Exercise> exercises)
    {
        Exercises = exercises;
    }
}