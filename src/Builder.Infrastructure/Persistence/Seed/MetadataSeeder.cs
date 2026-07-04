using Builder.Domain.Platform.Registry;
using Builder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Builder.Infrastructure.Persistence.Seed;

public static class MetadataSeeder
{
    public static async Task SeedAsync(BuilderDbContext context)
    {
        await SeedCategories(context);

        await context.SaveChangesAsync();
    }

    private static async Task SeedCategories(BuilderDbContext context)
    {
        if (await context.PlatformMetadataCategories.AnyAsync())
            return;

        var categories = new List<PlatformMetadataCategory>
        {
            new()
            {
                Code = "DATABASE_TYPE",
                Name = "Database Type",
                Description = "Database Data Types",
                DisplayOrder = 1,
                IsSystem = true
            },
            new()
            {
                Code = "BUSINESS_TYPE",
                Name = "Business Type",
                Description = "Business Data Types",
                DisplayOrder = 2,
                IsSystem = true
            },
            new()
            {
                Code = "CONTROL_TYPE",
                Name = "Control Type",
                Description = "UI Controls",
                DisplayOrder = 3,
                IsSystem = true
            },
            new()
            {
                Code = "VALIDATION_TYPE",
                Name = "Validation Type",
                Description = "Validation Rules",
                DisplayOrder = 4,
                IsSystem = true
            },
            new()
            {
                Code = "RULE_TYPE",
                Name = "Rule Type",
                Description = "Rule Engine",
                DisplayOrder = 5,
                IsSystem = true
            }
        };

        await context.PlatformMetadataCategories.AddRangeAsync(categories);
    }
}