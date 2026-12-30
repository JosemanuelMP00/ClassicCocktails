using ClassicCocktails.Application.DTOs.Cocktails;
using ClassicCocktails.Application.IRepositories;
using ClassicCocktails.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Repositories
{
    public class CocktailRepository : ICocktailRepository
    {
        private readonly ClassicCocktailsDbContext _dbContext;

        public CocktailRepository(ClassicCocktailsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<CocktailSummaryDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var cocktails = await _dbContext.Cocktails
                .OrderBy(c => c.Family.Name)
                .ThenBy(c => c.Name)
                .Select(c => new CocktailSummaryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Family = c.Family.Name,
                    Glass = c.Glass.Name,
                    IsServedOnIce = c.IsServedOnIce,
                    IsChilean = c.IsChilean
                })
                .ToListAsync(cancellationToken);
            
            return cocktails;
        }

        public async Task<CocktailDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var cocktail = await _dbContext.Cocktails
                .AsSingleQuery()
                .Where(c => c.Id == id)
                .Select(c => new CocktailDetailDto
                {
                    Name = c.Name,
                    Family = c.Family.Name,
                    History = c.History,
                    ServiceNote = c.ServiceNote,
                    Glass = c.Glass.Name,
                    Technique = c.Technique.Name,
                    IsServedOnIce = c.IsServedOnIce,
                    IsChilean = c.IsChilean,
                    Ingredients = c.CocktailIngredients
                        .OrderBy(ci => ci.SortOrder)
                        .Select(ci => new CocktailIngredientDto
                        {
                            Name = ci.Ingredient.Name,
                            Amount = ci.Amount,
                            Unit = ci.Unit,
                            Note = ci.Note,
                            IsOptional = ci.IsOptional
                        })
                        .ToList(),
                    Garnishes = c.CocktailGarnishes
                        .Select(cg => cg.Garnish.Name)
                        .OrderBy(name => name)
                        .ToList(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            return cocktail;
        }
    }
}
