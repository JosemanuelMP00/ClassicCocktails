using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class Ingredient
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<CocktailIngredient> CocktailIngredients { get; set; } = [];
        public ICollection<BaseIngredient> BaseIngredients { get; set; } = [];

    }
}
