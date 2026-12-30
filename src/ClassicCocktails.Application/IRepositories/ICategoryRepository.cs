using ClassicCocktails.Application.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.IRepositories
{
    public interface ICategoryRepository
    {
        Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);
    }
}
