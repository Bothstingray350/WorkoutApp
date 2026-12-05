namespace WorkoutApp.Models;

public class WeekSchedule
{
    private Dictionary<DayOfWeek, WorkoutDay> WorkoutDays;

    public WeekSchedule()
    {
        WorkoutDays = new Dictionary<DayOfWeek, WorkoutDay>
        {
            {DayOfWeek.Monday, new WorkoutDay()},
            {DayOfWeek.Tuesday, new WorkoutDay()},
            {DayOfWeek.Wednesday, new WorkoutDay()},
            {DayOfWeek.Thursday, new WorkoutDay()},
            {DayOfWeek.Friday, new WorkoutDay()},
            {DayOfWeek.Saturday, new WorkoutDay()},
            {DayOfWeek.Sunday, new WorkoutDay()}
        };
    }

    public WeekSchedule(Dictionary<DayOfWeek, WorkoutDay> workoutDays)
    {
        WorkoutDays = workoutDays;
    }

    public bool AddWorkoutDay(DayOfWeek day, WorkoutDay workoutDay)
    {
        try
        {
            WorkoutDays[day] = workoutDay;
            return true;
        } 
        catch (DivideByZeroException)// Don't know what exceptions will be raised, this will need to be replaced
        {
            Console.WriteLine($"Failed to add workout day {workoutDay} on day {day}"); // want to print user information as well if possible
            return false;
        }
    }

    public bool RemoveWorkoutDay(DayOfWeek day)
    {
        try
        {
            WorkoutDays[day] = new WorkoutDay();
            return true;
        } 
        catch (DivideByZeroException)// Don't know what exceptions will be raised, this will need to be replaced
        {
            Console.WriteLine($"Failed to add workout day on {day}"); // want to print user information as well if possible
            return false;
        }
    }
}