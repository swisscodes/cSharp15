using Microsoft.EntityFrameworkCore; // To use Include method.
using Northwind.EntityModels; // To use NorthwindDb, Category, Product.

partial class Program
{
    private static void QueryingCategories()
    {
        using NorthwindDb db = new();
        SectionTitle("Categories and how many products they have");

        // A query to get all categories and their related products.
        // This is a query definition. Nothing has executed against the database.
        IQueryable<Category>? categories = db.Categories
        // Get related products if Categories is not null.
        .AsNoTracking()
        ?.Include(c => c.Products);

        // You could call any of the following LINQ methods and nothing will be executed against the database:
        // Where, GroupBy, Select, SelectMany, OfType, OrderBy, ThenBy, Join, GroupJoin, Take, Skip, Reverse.
        // Usually, methods that return IEnumerable or IQueryable support deferred execution.
        // Usually, methods that return a single value do not support deferred execution.

        if (categories is null || !categories.Any())
        {
            Fail("No categories found.");
            return;
        }

        // Enumerating the query converts it to SQL and executes it against the database.
        // Execute query and enumerate results.
        foreach (Category category in categories)
        {
            Console.WriteLine($"{category.CategoryName} has {category.Products.Count} products.");
        }
    }
}