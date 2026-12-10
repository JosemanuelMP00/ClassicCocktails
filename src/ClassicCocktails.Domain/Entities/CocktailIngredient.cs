using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class CocktailIngredient
    {
        public int CocktailId { get; set; }
        public Cocktail Cocktail { get; set; } = null!;

        public int IngredientId { get; set; }
        public Ingredient Ingredient { get; set; } = null!;

        public decimal? Amount { get; set; }
        public string? Unit { get; set; }
        public string? Note { get; set; }
        public bool IsOptional { get; set; }
        public short SortOrder { get; set; }
    }
}
