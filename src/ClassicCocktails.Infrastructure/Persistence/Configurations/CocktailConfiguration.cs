using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence.Configurations
{
    public class CocktailConfiguration : IEntityTypeConfiguration<Cocktail>
    {
        public void Configure(EntityTypeBuilder<Cocktail> builder)
        {
            builder.HasIndex(c => c.Name).IsUnique();

            builder.Property(c => c.ServiceNote).HasMaxLength(200);
            builder.Property(c => c.IsChilean).HasDefaultValue(false);

            builder
                .HasOne(c => c.Family)
                .WithMany(f => f.Cocktails)
                .HasForeignKey(c => c.FamilyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(c => c.Glass)
                .WithMany(g => g.Cocktails)
                .HasForeignKey(c => c.GlassId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder
                .HasOne(c => c.Technique)
                .WithMany(t => t.Cocktails)
                .HasForeignKey(c => c.TechniqueId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
