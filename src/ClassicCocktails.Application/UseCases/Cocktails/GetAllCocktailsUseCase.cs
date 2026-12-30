using ClassicCocktails.Application.DTOs.Cocktails;
using ClassicCocktails.Application.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.UseCases.Cocktails
{
    public class GetAllCocktailsUseCase
    {
        private readonly ICocktailRepository _cocktailRepository;

        public GetAllCocktailsUseCase(ICocktailRepository cocktailRepository) 
        {
            _cocktailRepository = cocktailRepository;
        }

        public async Task<IReadOnlyList<CocktailSummaryDto>> ExecuteAsync(CancellationToken cancellationToken) 
        {
            return await _cocktailRepository.GetAllAsync(cancellationToken);
        }
    }
}
