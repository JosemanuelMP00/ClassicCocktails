using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.DTOs.Cocktails
{
    public sealed record CocktailDetailDto
    {
        public required string Name { get; init; }
        public required string Family { get; init; }
        public required string? History { get; init; }
        public required string? ServiceNote { get; init; }
        public required string Glass { get; init; }
        public required string Technique { get; init; }
        public required bool IsServedOnIce { get; init; }
        public required bool IsChilean { get; init; }
        public required IReadOnlyList<CocktailIngredientDto> Ingredients { get; init; }
        public required IReadOnlyList<string> Garnishes { get; init; }

    }
}
