using ClassicCocktails.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.IRepositories
{
    public interface ICocktailRepository
    {
        Task<IReadOnlyList<CocktailSummaryDto>> GetAllAsync(CancellationToken cancellationToken);
        Task<CocktailDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
