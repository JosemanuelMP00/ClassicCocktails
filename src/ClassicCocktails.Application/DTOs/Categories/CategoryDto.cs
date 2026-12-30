using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.DTOs.Categories
{
    public sealed record CategoryDto
    {
        public required string Name { get; init; }
        public required IReadOnlyList<IngredientDto> Ingredients { get; init; }
    }
}
