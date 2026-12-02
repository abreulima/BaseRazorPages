using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;

namespace BaseRazorPages.Pages
{
    public class AddRecipeModel : PageModel
    {

        public List<Ingredient> AvailableIngredients { get; set; } = new();


        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            //foreach (var ingredient in Recipe.Ingredients)
            //{
            //    Console.WriteLine(ingredient);
            //}

            // Guardar receita na base de dados

            return Page();
        }
    }
}
