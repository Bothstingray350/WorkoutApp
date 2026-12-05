namespace WorkoutApp.Models;

public class WeekScheduleLog
{
    private Dictionary<DayOfWeek, WorkoutDayLog> WorkoutDays;
    private DateTime DayModified;

    public WeekScheduleLog()
    {
        WorkoutDays = new Dictionary<DayOfWeek, WorkoutDayLog>
        {
            {DayOfWeek.Monday, new WorkoutDayLog()},
            {DayOfWeek.Tuesday, new WorkoutDayLog()},
            {DayOfWeek.Wednesday, new WorkoutDayLog()},
            {DayOfWeek.Thursday, new WorkoutDayLog()},
            {DayOfWeek.Friday, new WorkoutDayLog()},
            {DayOfWeek.Saturday, new WorkoutDayLog()},
            {DayOfWeek.Sunday, new WorkoutDayLog()}
        };
    }

    public WeekScheduleLog(Dictionary<DayOfWeek, WorkoutDayLog> workoutDays)
    {
        WorkoutDays = workoutDays;
    }
}