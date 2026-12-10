using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public short? SortOrder { get; set; }

        public ICollection<Ingredient> Ingredients { get; set; } = [];
    }
}
