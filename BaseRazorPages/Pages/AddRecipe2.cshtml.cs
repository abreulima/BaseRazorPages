using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;

namespace BaseRazorPages.Pages
{
    public class AddRecipe2Model : PageModel
    {

        private readonly IngredientsServices _ingredientServices;
        private readonly DifficultyServices _difficultyServices;
        private readonly CategoryServices _categoryServices;

        public List<Ingredient> AvaiableIngredients { get; set; } = new();
        public List<Difficulty> Difficulties { get; set; } = new();
        public List<Category> Categories { get; set; } = new();

        [BindProperty]
        public int DifficultyId { get; set; }


        [BindProperty]
        public int CategoryID { get; set; }

        [BindProperty]
        public Recipe Recipe { get; set; } = new Recipe();


        public AddRecipe2Model(
            IngredientsServices ingredientsServices, 
            DifficultyServices difficultyServices,
            CategoryServices categoryServices)
        {
            _ingredientServices = ingredientsServices;
            _difficultyServices = difficultyServices;
            _categoryServices = categoryServices;
        }

        public void OnGet()
        {
            AvaiableIngredients = _ingredientServices.GetAllIngredients();
            Difficulties = _difficultyServices.GetAllDifficulties();
            Categories = _categoryServices.GetAllCategories();
        }

        public IActionResult OnPost()
        {
            AvaiableIngredients = _ingredientServices.GetAllIngredients();
            Difficulties = _difficultyServices.GetAllDifficulties();
            Categories = _categoryServices.GetAllCategories();

            Console.WriteLine(Recipe.Name);
            Console.WriteLine(CategoryID);
            Console.WriteLine(DifficultyId);

            foreach (var addedIngredients in Recipe.Ingredients)
            {
                Console.WriteLine(addedIngredients.Id);
            }



            return Page();
        }

    }
}
