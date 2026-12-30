using ClassicCocktails.Application.DTOs.Categories;
using ClassicCocktails.Application.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.UseCases.Categories
{
    public class GetAllCategoriesUseCase
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetAllCategoriesUseCase(ICategoryRepository categoryRepository) 
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IReadOnlyList<CategoryDto>> ExecuteAsync(CancellationToken cancellationToken) 
        {
            return await _categoryRepository.GetAllAsync(cancellationToken);
        }
    }
}
