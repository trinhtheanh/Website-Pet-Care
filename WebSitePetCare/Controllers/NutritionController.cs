using WebSitePetCare.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebSitePetCare.Controllers
{
    public class NutritionController : Controller
    {
        [HttpGet]
        public IActionResult Calculate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Calculate(PetNutritionInputModel input)
        {
            double caloriePerKg = 0;
            string note = "";

            if (input.PetType.ToLower() == "cat")
            {
                caloriePerKg = 60; // Simple rule of thumb
                note = "Tính theo 60 kcal mỗi kg cho mèo.";
            }
            else if (input.PetType.ToLower() == "dog")
            {
                if (input.ActivityLevel.ToLower() == "low") caloriePerKg = 70;
                else if (input.ActivityLevel.ToLower() == "medium") caloriePerKg = 90;
                else caloriePerKg = 110;

                note = $"Tính theo mức hoạt động '{input.ActivityLevel}' cho chó.";
            }

            double dailyCalories = caloriePerKg * input.WeightKg;
            double foodGrams = dailyCalories / 3.5; // Assume 3.5 kcal/gram for dry food

            var result = new PetNutritionResultModel
            {
                DailyCalories = dailyCalories,
                SuggestedFoodGrams = foodGrams,
                Note = note
            };

            ViewBag.Result = result;
            return View(input);
        }
    }
}
