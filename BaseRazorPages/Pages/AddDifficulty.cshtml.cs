using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Models;
using Services;

namespace BaseRazorPages.Pages
{
    public class AddDifficultyModel : PageModel
    {

        [BindProperty]
        [Required]
        public string Name { get; set; }

        private readonly DifficultyServices _difficultyService;
        public AddDifficultyModel(DifficultyServices difficultyService)
        {
            _difficultyService = difficultyService;
        }

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Difficulty difficulty = new Difficulty();
            difficulty.Name = Name;

            _difficultyService.AddDifficulty(difficulty);

            return RedirectToPage("/Index");

        }
    }
}
