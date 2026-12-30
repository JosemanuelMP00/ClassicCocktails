using ClassicCocktails.Application.UseCases.Categories;
using ClassicCocktails.Application.UseCases.Cocktails;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassicCocktails.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services) 
        {
            services.AddScoped<GetAllCocktailsUseCase>();
            services.AddScoped<GetCocktailByIdUseCase>();

            services.AddScoped<GetAllCategoriesUseCase>();

            return services;
        }
    }
}
