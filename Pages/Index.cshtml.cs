using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkoutApp.Models;

namespace Desktop.Pages;

public class IndexModel : PageModel
{
    public WorkoutDay Today = new WorkoutDay();
    public void OnGet()
    {
        Cardio run = new Cardio("Easy run", "Jog around the park", "", "", 20, "Easy");
        Today.AddExercise(run);
        WeightLifting bench = new WeightLifting("Bench Press", "", "Prepare a barbell with weight, lay on bench, put hands on barbell a shoulders width apart, de-rack, bring barbell down to chest just above the nipple, press straight back up, repeat", "", 125, 8, "Chest;Triceps");
        Today.AddExercise(bench);
    }
}
