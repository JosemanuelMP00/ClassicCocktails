using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence
{
    public class ClassicCocktailsDbContext : DbContext
    {
        public ClassicCocktailsDbContext(DbContextOptions<ClassicCocktailsDbContext> options) : base(options)
        {

        }

        public DbSet<Base> Bases { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Cocktail> Cocktails { get; set; } = null!;
        public DbSet<Family> Families { get; set; } = null!;
        public DbSet<Garnish> Garnishes { get; set; } = null!;
        public DbSet<Glass> Glasses { get; set; } = null!;
        public DbSet<Ingredient> Ingredients { get; set; } = null!;
        public DbSet<Technique> Techniques { get; set; } = null!;
        public DbSet<CocktailIngredient> CocktailIngredients { get; set; } = null!;
        public DbSet<CocktailGarnish> CocktailGarnishes { get; set; } = null!;
        public DbSet<BaseIngredient> BaseIngredients { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClassicCocktailsDbContext).Assembly);
        }
    }
}
