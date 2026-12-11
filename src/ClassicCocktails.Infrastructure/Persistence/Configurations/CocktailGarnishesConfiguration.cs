using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence.Configurations
{
    public class CocktailGarnishesConfiguration : IEntityTypeConfiguration<CocktailGarnish>
    {
        public void Configure(EntityTypeBuilder<CocktailGarnish> builder)
        {
            builder.HasIndex(cg => new { cg.CocktailId, cg.GarnishId }).IsUnique();

            builder
                .HasOne(cg => cg.Cocktail)
                .WithMany(c => c.CocktailGarnishes)
                .HasForeignKey(cg => cg.CocktailId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder
                .HasOne(cg => cg.Garnish)
                .WithMany(g => g.CocktailGarnishes)
                .HasForeignKey(cg => cg.GarnishId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
