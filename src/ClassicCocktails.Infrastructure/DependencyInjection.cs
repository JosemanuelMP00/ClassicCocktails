using ClassicCocktails.Application.IRepositories;
using ClassicCocktails.Infrastructure.Persistence;
using ClassicCocktails.Infrastructure.Persistence.Seed;
using ClassicCocktails.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString) 
        {
            services.AddDbContext<ClassicCocktailsDbContext>(options =>
                options.UseNpgsql(connectionString)
                       .UseSnakeCaseNamingConvention()
                       .UseSeeding((context, _) => ClassicCocktailsSeeder.Seed(context))
                       .UseAsyncSeeding((context, _, cancellationToken) =>
                            ClassicCocktailsSeeder.SeedAsync(context, cancellationToken)));

            services.AddScoped<ICocktailRepository, CocktailRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();

            return services;
        }
    }
}
