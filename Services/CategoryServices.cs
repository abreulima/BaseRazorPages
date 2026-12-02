using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Models;

namespace Services
{
    public class CategoryServices
    {

        private readonly CategoryRepository _categoryRepository;

        public CategoryServices(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepository.GetDifficulties();
        }

        public void  AddCategory(Category category)
        {
            _categoryRepository.AddCategory(category);
        }

    }
}
