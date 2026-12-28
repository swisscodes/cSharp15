using Microsoft.EntityFrameworkCore;               // For UseSqlite(...)
using Microsoft.Extensions.DependencyInjection;  // For IServiceCollection

namespace Northwind.EntityModels;

public static class NorthwindDbExtensions
{
    /// <summary>
    /// Registers a factory for creating NorthwindDb instances using SQLite.
    /// </summary>
    /// <param name="services">The dependency injection container.</param>
    /// <param name="databaseName">The database filename (default: "Northwind.db").</param>
    /// <returns>The same IServiceCollection so you can chain more calls.</returns>
    public static IServiceCollection AddNorthwindDb(
        this IServiceCollection services, // "this" makes it an extension method
        string databaseName = "Northwind.db")
    {
        // 1. Locate the .db file by walking up from the app's output folder.
        string path = FindFileInCurrentOrParentDirectories(databaseName);

        // 2. Log where we found the database (fall back to console if logging fails).
        try
        {
            NorthwindDbLogger.WriteLine($"Database path: {path}");
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }

        // 3. Safety check before handing the path to Entity Framework.
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                message: $"{path} not found.",
                fileName: path);
        }

        // 4. Register a DbContext FACTORY (recommended for Blazor instead of AddDbContext).
        services.AddDbContextFactory<NorthwindDb>(options =>
        {
            // "Data Source" is the modern SQLite connection string key.
            options.UseSqlite($"Data Source={path}");

            // Log every SQL query EF Core executes.
            options.LogTo(
                NorthwindDbLogger.WriteLine,
                [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuting]);
        });

        // Return "services" so Program.cs can chain calls like:
        // builder.Services.AddNorthwindDb().AddSomethingElse();
        return services;
    }

    /// <summary>
    /// Searches for a file starting in the given folder (or app base folder),
    /// then checks each parent folder until it finds the file or hits the root.
    /// </summary>
    private static string FindFileInCurrentOrParentDirectories(
        string fileName,
        string? startingDirectory = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        string start = Path.GetFullPath(
            startingDirectory ?? AppContext.BaseDirectory);

        if (!Directory.Exists(start))
        {
            throw new DirectoryNotFoundException(
                $"The starting directory does not exist: {start}");
        }

        DirectoryInfo? directory = new(start);

        while (directory is not null)
        {
            string candidate = Path.Combine(directory.FullName, fileName);

            if (File.Exists(candidate))
            {
                return candidate;
            }

            // Move one folder up (returns null when at the filesystem root).
            directory = directory.Parent;
        }

        throw new FileNotFoundException(
            $"Could not find '{fileName}' in '{start}' or any of its parent directories.",
            fileName);
    }
}
