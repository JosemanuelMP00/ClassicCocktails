using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class Technique
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public ICollection<Cocktail> Cocktails { get; set; } = [];
    }
}
