using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkoutApp.Models;

namespace WorkoutApp.Pages;

public class IndexModel : PageModel
{
    public WeekSchedule schedule = new WeekSchedule();
    public void OnGet()
    {

        WeightLifting w1 = new WeightLifting("name1", "desc1", "steps1", "notes1", 1, 1, "muscle groups1");
        Cardio c1 = new Cardio("name2", "desc2", "steps2", "notes2", 1, "muscle groups2");
        Calisthenics cal1 = new Calisthenics("name3", "desc3", "steps3", "notes3", 1, 1);
        List<Exercise> monlist = [w1, c1, cal1];
        WorkoutDay monworkout = new WorkoutDay(monlist, "Monday Workout", "Chest");
        schedule.SetWorkoutDay(DayOfWeek.Monday, monworkout);

        WeightLifting w2 = new WeightLifting("name1", "desc1", "steps1", "notes1", 1, 1, "muscle groups1");
        Cardio c2 = new Cardio("name2", "desc2", "steps2", "notes2", 1, "muscle groups2");
        Calisthenics cal2 = new Calisthenics("name3", "desc3", "steps3", "notes3", 1, 1);
        List<Exercise> wedlist = [w2, c2, cal2];
        WorkoutDay wedworkout = new WorkoutDay(wedlist, "Wednesday Workout", "Shoulders");
        schedule.SetWorkoutDay(DayOfWeek.Wednesday, wedworkout);

        WeightLifting w3 = new WeightLifting("name1", "desc1", "steps1", "notes1", 1, 1, "muscle groups1");
        Cardio c3 = new Cardio("name2", "desc2", "steps2", "notes2", 1, "muscle groups2");
        Calisthenics cal3 = new Calisthenics("name3", "desc3", "steps3", "notes3", 1, 1);
        List<Exercise> frilist = [w3, c3, cal3];
        WorkoutDay friworkout = new WorkoutDay(frilist, "Friday Workout", "Legs");
        schedule.SetWorkoutDay(DayOfWeek.Friday, friworkout);
    }
}
