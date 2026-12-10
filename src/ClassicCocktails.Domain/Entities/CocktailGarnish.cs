using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class CocktailGarnish
    {
        public int CocktailId { get; set; }
        public Cocktail Cocktail { get; set; } = null!;

        public int GarnishId { get; set; }
        public Garnish Garnish { get; set; } = null!;
    }
}
