using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence.Configurations
{
    public class CocktailIngredientConfiguration : IEntityTypeConfiguration<CocktailIngredient>
    {
        public void Configure(EntityTypeBuilder<CocktailIngredient> builder)
        {
            builder.HasIndex(ci => new { ci.CocktailId, ci.IngredientId }).IsUnique();

            builder.Property(ci => ci.Amount).HasPrecision(6, 2);
            builder.Property(ci => ci.Unit).HasMaxLength(10);
            builder.Property(ci => ci.Note).HasMaxLength(200);
            builder.Property(ci => ci.IsOptional).HasDefaultValue(false);

            builder
                .HasOne(ci => ci.Cocktail)
                .WithMany(c => c.CocktailIngredients)
                .HasForeignKey(ci => ci.CocktailId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder
                .HasOne(ci => ci.Ingredient)
                .WithMany(i => i.CocktailIngredients)
                .HasForeignKey(ci => ci.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
