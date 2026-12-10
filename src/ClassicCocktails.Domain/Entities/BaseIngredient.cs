using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class BaseIngredient
    {
        public int BaseId { get; set; }
        public Base Base { get; set; } = null!;

        public int IngredientId { get; set; }
        public Ingredient Ingredient { get; set; } = null!;
    }
}
