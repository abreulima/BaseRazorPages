using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;

namespace BaseRazorPages.Pages
{
    public class ShowDifficultiesModel : PageModel
    {

        private readonly DifficultyServices _difficultyService;

        public ShowDifficultiesModel(DifficultyServices difficultyService)
        { 
            _difficultyService = difficultyService;
        }

        public List<Difficulty> difficulties;

        public void OnGet()
        {
            difficulties = _difficultyService.GetAllDifficulties();
        }
    }
}
