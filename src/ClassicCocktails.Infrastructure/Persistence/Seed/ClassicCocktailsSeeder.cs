using ClassicCocktails.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ClassicCocktails.Infrastructure.Persistence.Seed
{
    internal static class ClassicCocktailsSeeder
    {
        private const string ResourceName = "data-cocktails.json";
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private static SeedData LoadData()
        {
            using var stream = typeof(ClassicCocktailsSeeder).Assembly.GetManifestResourceStream(ResourceName)
                ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' not found.");
             
            return JsonSerializer.Deserialize<SeedData>(stream, JsonOptions)
                ?? throw new InvalidOperationException("Seed file is empty");
        }

        private static T Find<T>(Dictionary<string, T> items, string name) 
        {
            return items.TryGetValue(name, out var item)
                ? item
                : throw new InvalidOperationException($"Seed data error: {typeof(T).Name} '{name}' does not exist.");
        }

        private static void AddSeedData(DbContext context) 
        {
            var data = LoadData();

            var categories = data.Categories
                .Select((name, index) => new Category { Name = name, SortOrder = (short)(index + 1) })
                .ToDictionary(c => c.Name);

            var ingredients = data.Ingredients
                .Select(i => new Ingredient { Name = i.Name, Category = Find<Category>(categories, i.Category) })
                .ToDictionary(i => i.Name);

            var glasses = data.Glasses
                .Select(name => new Glass { Name = name })
                .ToDictionary(g => g.Name);

            var families = data.Families
                .Select(name => new Family { Name = name })
                .ToDictionary(f => f.Name);

            var techniques = data.Techniques
                .Select(name => new Technique { Name = name })
                .ToDictionary(t => t.Name);

            var garnishes = data.Garnishes
                .Select(name => new Garnish { Name = name })
                .ToDictionary(g => g.Name);

            var bases = data.Bases.Select(b => new Base 
            {
                Name = b.Name,
                Description = b.Description,
                BaseIngredients = b.Ingredients
                    .Select(name => new BaseIngredient { Ingredient = Find<Ingredient>(ingredients, name) })
                    .ToList()
            }).ToList();

            var cocktails = data.Cocktails.Select(c => new Cocktail 
            {
                Name = c.Name,
                IsServedOnIce = c.IsServedOnIce,
                IsChilean = c.IsChilean,
                ServiceNote = c.ServiceNote,
                History = c.History,
                Family = Find<Family>(families, c.Family),
                Technique = Find<Technique>(techniques, c.Technique),
                Glass = Find<Glass>(glasses, c.Glass),
                CocktailIngredients = c.Ingredients
                    .Select((i, index) => new CocktailIngredient 
                    {
                        Ingredient = Find<Ingredient>(ingredients, i.Ingredient),
                        Amount = i.Amount,
                        Unit = i.Unit,
                        Note = i.Note,
                        IsOptional = i.IsOptional,
                        SortOrder = (short)(index + 1)
                    })
                    .ToList(),
                CocktailGarnishes = c.Garnishes
                    .Select(name => new CocktailGarnish { Garnish = Find<Garnish>(garnishes, name) })
                    .ToList()
            }).ToList();

            context.Set<Category>().AddRange(categories.Values);
            context.Set<Ingredient>().AddRange(ingredients.Values);
            context.Set<Glass>().AddRange(glasses.Values);
            context.Set<Technique>().AddRange(techniques.Values);
            context.Set<Family>().AddRange(families.Values);
            context.Set<Garnish>().AddRange(garnishes.Values);
            context.Set<Base>().AddRange(bases);
            context.Set<Cocktail>().AddRange(cocktails);
        }

        public static void Seed(DbContext context) 
        {
            if (context.Set<Cocktail>().Any()) return;

            AddSeedData(context);
            context.SaveChanges();
        }

        public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken) 
        {
            if (await context.Set<Cocktail>().AnyAsync(cancellationToken)) return;

            AddSeedData(context);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
