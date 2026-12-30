using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.DTOs.Cocktails
{
    public sealed record CocktailIngredientDto
    {
        public required string Name { get; init; }
        public required decimal? Amount { get; init; }
        public required string? Unit { get; init; }
        public required string? Note { get; init; }
        public required bool IsOptional { get; init; }
    }
}
