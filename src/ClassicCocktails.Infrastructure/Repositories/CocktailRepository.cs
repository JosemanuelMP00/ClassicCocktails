using ClassicCocktails.Application.DTOs;
using ClassicCocktails.Application.IRepositories;
using ClassicCocktails.Domain.Entities;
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
                .Select(c => new CocktailSummaryDto(
                    c.Id,
                    c.Name,
                    c.Family.Name,
                    c.Glass.Name,
                    c.IsServedOnIce,
                    c.IsChilean
                    ))
                .ToListAsync(cancellationToken);
            
            return cocktails;
        }

        public async Task<Cocktail?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var cocktail = await _dbContext.Cocktails
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            return cocktail;
        }
    }
}
