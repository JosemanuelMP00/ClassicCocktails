using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application.DTOs
{
    public sealed record CocktailSummaryDto(
        int Id,
        string Name,
        string Family,
        string Glass,
        bool IsServedOnIce,
        bool IsChilean
        );
}
