using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.DTOs.Cocktails
{
    public sealed record CocktailSummaryDto 
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required string Family { get; init; }
        public required string Glass { get; init; }
        public required bool IsServedOnIce { get; init; }
        public required bool IsChilean { get; init; }
    }
}
