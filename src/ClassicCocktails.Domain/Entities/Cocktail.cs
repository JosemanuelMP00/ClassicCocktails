using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Domain.Entities
{
    public class Cocktail
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required bool IsServedOnIce { get; set; }
        public bool IsChilean { get; set; }
        public string? ServiceNote { get; set; }
        public string? History { get; set; }

        public int FamilyId { get; set; }
        public Family Family { get; set; } = null!;

        public int GlassId { get; set; }
        public Glass Glass { get; set; } = null!;

        public int TechniqueId { get; set; }
        public Technique Technique { get; set; } = null!;

        public ICollection<CocktailIngredient> CocktailIngredients { get; set; } = [];
        public ICollection<CocktailGarnish> CocktailGarnishes { get; set; } = [];
    }
}
