using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.DTOs.Categories
{
    public sealed record IngredientDto
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
    }
}
