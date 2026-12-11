using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence.Configurations
{
    public class TechniquesConfiguration : IEntityTypeConfiguration<Technique>
    {
        public void Configure(EntityTypeBuilder<Technique> builder)
        {
            builder.HasIndex(t => t.Name).IsUnique();
        }
    }
}
