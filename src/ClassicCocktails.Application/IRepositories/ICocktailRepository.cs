using ClassicCocktails.Application.DTOs;
using ClassicCocktails.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.IRepositories
{
    public interface ICocktailRepository
    {
        Task<IReadOnlyList<CocktailSummaryDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<Cocktail?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
