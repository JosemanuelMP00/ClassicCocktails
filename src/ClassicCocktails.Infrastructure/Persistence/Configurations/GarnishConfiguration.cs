using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure.Persistence.Configurations
{
    public class GarnishConfiguration : IEntityTypeConfiguration<Garnish>
    {
        public void Configure(EntityTypeBuilder<Garnish> builder)
        {
            builder.HasIndex(g => g.Name).IsUnique();
        }
    }
}
