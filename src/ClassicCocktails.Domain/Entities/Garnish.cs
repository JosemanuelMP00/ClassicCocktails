using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class Garnish
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public ICollection<CocktailGarnish> CocktailGarnishes { get; set; } = [];
    }
}
