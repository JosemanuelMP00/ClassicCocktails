using ClassicCocktails.Application.IRepositories;
using ClassicCocktails.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.UseCases.Cocktails
{
    public class GetCocktailByIdUseCase
    {
        private readonly ICocktailRepository _cocktailRepository;

        public GetCocktailByIdUseCase(ICocktailRepository cocktailRepository) 
        {
            _cocktailRepository = cocktailRepository;
        }

        public async Task<Cocktail?> ExecuteAsync(int id, CancellationToken cancellationToken) 
        {
            return await _cocktailRepository.GetByIdAsync(id, cancellationToken);
        }
    }
}
