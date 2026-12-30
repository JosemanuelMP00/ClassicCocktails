using ClassicCocktails.Application.DTOs.Categories;
using ClassicCocktails.Application.IRepositories;
using ClassicCocktails.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ClassicCocktailsDbContext _dbContext;

        public CategoryRepository(ClassicCocktailsDbContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var categories = await _dbContext.Categories
                .OrderBy(c => c.SortOrder)
                .Select(c => new CategoryDto
                {
                    Name = c.Name,
                    Ingredients = c.Ingredients
                        .OrderBy(i => i.Name)
                        .Select(i => new IngredientDto
                        {
                            Id = i.Id,
                            Name = i.Name
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            return categories;
        }
    }
}
