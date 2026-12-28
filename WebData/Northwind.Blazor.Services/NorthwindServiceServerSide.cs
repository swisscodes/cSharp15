using Microsoft.EntityFrameworkCore; // To use EF Core async methods.
using Northwind.EntityModels;

namespace Northwind.Blazor.Services;

public class NorthwindServiceServerSide(IDbContextFactory<NorthwindDb> contextFactory) : INorthwindService
{
    private readonly IDbContextFactory<NorthwindDb> _contextFactory = contextFactory;

    public async Task<List<Customer>> GetCustomersAsync()
    {
        await using NorthwindDb db = await _contextFactory.CreateDbContextAsync();
        return await db.Customers
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Customer>> GetCustomersAsync(string country)
    {
        if (string.IsNullOrWhiteSpace(country))
        {
            return await GetCustomersAsync();
        }
        await using NorthwindDb db = await _contextFactory.CreateDbContextAsync();
        string normalized = country.ToLower();
        return await db.Customers
            .AsNoTracking()
            .Where(c => c.Country != null && c.Country.ToLower() == normalized)
            .ToListAsync();
    }

    public async Task<Customer?> GetCustomerAsync(string id)
    {
        await using NorthwindDb db = await _contextFactory.CreateDbContextAsync();
        return await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == id);
    }

    public async Task<Customer> CreateCustomerAsync(Customer c)
    {
        await using NorthwindDb db = await _contextFactory.CreateDbContextAsync();
        db.Customers.Add(c);
        await db.SaveChangesAsync();
        return c;
    }

    public async Task<Customer> UpdateCustomerAsync(Customer c)
    {
        await using NorthwindDb db = await _contextFactory.CreateDbContextAsync();
        db.Customers.Update(c);
        await db.SaveChangesAsync();
        return c;
    }

    /* TODO: Replace hard delete with soft delete 
        (IsActive = false) or check for existing Orders before deleting.
        In real DB, we would not delete a Customer if they have existing Orders.  We would either set an IsActive flag to false or throw an exception.  For this demo, we will just delete the Customer.
    */
    public async Task DeleteCustomerAsync(string id)
    {
        await using NorthwindDb db = await _contextFactory.CreateDbContextAsync();
        Customer? customer = await db.Customers.FindAsync(id);

        if (customer == null)
        {
            return;
        }

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
    }
}
