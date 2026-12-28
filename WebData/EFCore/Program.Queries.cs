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


    private static void FilteredIncludes()
    {
        using NorthwindDb db = new();
        SectionTitle("Products with a minimum number of units in stock");
        string? input;
        int stock;
        do
        {
            Console.Write("Enter a minimum for units in stock: ");
            input = Console.ReadLine();
        } while (!int.TryParse(input, out stock));

        List<Category>? categories = db.Categories
            ?.AsNoTracking()
            ?.Include(c => c.Products.Where(p => p.UnitsInStock >= stock))
            .ToList();

        if (categories is not null && categories.Count != 0)
        {
            foreach (Category c in categories)
            {
                Console.WriteLine($"{c.CategoryName} has {c.Products.Count} products with a minimum of {stock} units in stock.");

                foreach (Product p in c.Products)
                {
                    Console.WriteLine($" {p.ProductName} has {p.UnitsInStock} units in stock.");
                }
            }
        }
        else
        {
            Fail("No categories found.");
            return;
        }
    }

    private static void QueryingProducts()
    {
        using NorthwindDb db = new();
        SectionTitle("Products that cost more than a price, highest at top");
        string? input;
        decimal price;
        do
        {
            Console.Write("Enter a minimum price: ");
            input = Console.ReadLine();
        } while (!decimal.TryParse(input, out price));

        IQueryable<Product>? products = db.Products
            .TagWith("Products filtered by price and sorted.")
            .AsNoTracking()
            .Where(p => p.UnitPrice > price)
            .OrderByDescending(p => p.UnitPrice)
            .Select(p => new Product
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                UnitPrice = p.UnitPrice
            });

        Info($"ToQueryString: {products.ToQueryString()}");

        List<Product> results = products.ToList();


        if (results.Count != 0)
        {
            foreach (Product product in results)
            {
                Console.WriteLine(value: $"{product.ProductName} costs {product.UnitPrice:C}.");
            }
        }
        else
        {
            Fail("No products found.");
            return;
        }
    }

    private static void GettingOneProduct()
    {
        using NorthwindDb db = new();
        SectionTitle("Getting one product by primary key");
        string? input;
        int id;
        do
        {
            Console.Write("Enter a product ID: ");
            input = Console.ReadLine();
        } while (!int.TryParse(input, out id));

        Product? product = db.Products.First(p => p.ProductId == id); // find is better this is just educational purpose

        Info($"First: {product?.ProductName}");

        if (product is not null)
        {
            Console.WriteLine($"{product.ProductName} costs {product.UnitPrice:C}.");
        }
        else
        {
            Fail($"No product found with ID {id}.");
            return;
        }
    }


    private static void QueryingProductsWithLike()
    {
        using NorthwindDb db = new();
        SectionTitle("Products that contain a string");
        string? input;
        do
        {
            Console.Write("Enter a string to search for in product names: ");
            input = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(input));

        IQueryable<Product>? products = db.Products
            .TagWith("Products filtered by name.")
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.ProductName, $"%{input}%"))
            .OrderBy(p => p.ProductName)
            .Select(p => new Product
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                UnitPrice = p.UnitPrice,
                Discontinued = p.Discontinued
            });

        Info($"ToQueryString: {products.ToQueryString()}");

        List<Product> results = products.ToList();

        if (results.Count != 0)
        {
            foreach (Product product in results)
            {
                Console.WriteLine($"{product.ProductName} costs {product.UnitPrice:C}. " +
                $"Discontinued: {product.Discontinued}");
            }
        }
        else
        {
            Fail($"No products found containing '{input}'.");
            return;
        }
    }

    private static void GetProductUsingSql()
    {
        using NorthwindDb db = new();
        SectionTitle("Get a product using raw SQL");
        string? input;
        int id;
        do
        {
            Console.Write("Enter a product ID: ");
            input = Console.ReadLine();
        } while (!int.TryParse(input, out id));

        Product? product = db.Products.FromSql(
            $"SELECT * FROM Products WHERE ProductId = {id}")
            .AsNoTracking()
            .FirstOrDefault();

        Info($"FromSqlRaw: {product?.ProductName}");

        if (product is not null)
        {
            Console.WriteLine($"{product.ProductName} costs {product.UnitPrice:C}.");
        }
        else
        {
            Fail($"No product found with ID {id}.");
            return;
        }
    }
}