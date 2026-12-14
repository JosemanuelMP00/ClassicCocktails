using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence.Seed
{
    internal sealed record SeedData(
        List<string> Categories,
        List<string> Glasses,
        List<string> Techniques,
        List<string> Families,
        List<string> Garnishes,
        List<SeedCocktail> Cocktails,
        List<SeedIngredient> Ingredients,
        List<SeedBase> Bases);

    internal sealed record SeedCocktail(
        string Name,
        bool IsServedOnIce,
        bool IsChilean,
        string? ServiceNote,
        string? History,
        string Family,
        string Glass,
        string Technique,
        List<SeedCocktailIngredient> Ingredients,
        List<string> Garnishes);

    internal sealed record SeedIngredient(string Name, string Category);
    internal sealed record SeedBase(string Name, string Description, List<string> Ingredients);
    internal sealed record SeedCocktailIngredient(
        string Ingredient,
        decimal? Amount,
        string? Unit,
        string? Note,
        bool IsOptional);
}
