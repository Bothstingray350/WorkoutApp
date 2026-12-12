namespace WorkoutApp.Models;

public class WeekSchedule
{
    public Dictionary<DayOfWeek, WorkoutDay> WorkoutDays {get;}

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

    public void SetWorkoutDay(DayOfWeek day, WorkoutDay workoutDay)
    {
        WorkoutDays[day] = workoutDay;
    }

    public void ClearWorkoutDay(DayOfWeek day)
    {
        WorkoutDays[day] = new WorkoutDay();
    }
    public WorkoutDay GetWorkoutDay(DayOfWeek day)
    {
        return WorkoutDays[day];
    }
}