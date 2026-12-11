using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence.Configurations
{
    public class BaseIngredientConfiguration : IEntityTypeConfiguration<BaseIngredient>
    {
        public void Configure(EntityTypeBuilder<BaseIngredient> builder)
        {
            builder.HasIndex(bi => new { bi.BaseId, bi.IngredientId }).IsUnique();

            builder
                .HasOne(bi => bi.Base)
                .WithMany(b => b.BaseIngredients)
                .HasForeignKey(bi => bi.BaseId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder
                .HasOne(bi => bi.Ingredient)
                .WithMany(i => i.BaseIngredients)
                .HasForeignKey(bi => bi.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
