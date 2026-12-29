using Microsoft.AspNetCore.Mvc; // To use ProblemDetails.
using Microsoft.EntityFrameworkCore; // To use ToArrayAsync and so on.
using Microsoft.EntityFrameworkCore.ChangeTracking; // To use EntityEntry<T>.
using Northwind.EntityModels; // To use NorthwindDb and Customer.
using System.ComponentModel.DataAnnotations; // To use [Required].

static class WebApplicationExtensions
{
    /* internal means: "Accessible anywhere inside the same project (assembly), and hidden from all other projects." */
    internal static void MapCustomers(this WebApplication app)
    {
        // GET: /customers
        app.MapGet(pattern: "/customers", handler: async (NorthwindDb db) =>
        {
            return await db.Customers.ToArrayAsync();
        });

        // GET: /customers/in/[country]
        app.MapGet(pattern: "/customers/in/{country}", handler: async (string country, NorthwindDb db) =>
        {
            return await db.Customers
                .Where(customer => customer.Country == country)
                .ToArrayAsync();
        });

        // GET: /customers/[id]
        app.MapGet("/customers/{id:regex(^[A-Za-z]{{5}}$)}",
            async Task<IResult> (string id, NorthwindDb db) =>
            {
                id = id.ToUpper(); // Normalize to uppercase.
                Customer? customer = await db.Customers.FindAsync(id);
                if (customer is null)
                {
                    return TypedResults.NotFound(); // 404 Resource not found.
                }
                return TypedResults.Ok(customer); // 200 OK with customer in body.
            })
            .WithName("GetCustomerById");

        // POST: /customers
        // BODY: Customer (JSON)
        app.MapPost(
            pattern: "/customers",
            handler: async Task<IResult> (Customer? c, NorthwindDb db) =>
            {
                if (c is null)
                {
                    return TypedResults.BadRequest(); // 400 Bad Request.
                }

                c.CustomerId = c.CustomerId.ToUpper(); // Normalize to uppercase.

                // Add to database using EF Core.
                EntityEntry<Customer> added = await db.Customers.AddAsync(c);
                int affected = await db.SaveChangesAsync();

                if (affected == 1)
                {
                    return TypedResults.CreatedAtRoute( // 201 Created.
                        routeName: "GetCustomerById",
                        routeValues: new
                        {
                            id = c.CustomerId
                        },
                        value: c);
                }
                else
                {
                    return TypedResults.BadRequest("Failed to create customer.");
                }
            });

        // PUT: /customers/[id]
        // BODY: Customer (JSON)
        app.MapPut(
            pattern: "/customers/{id:regex(^[A-Za-z]{{5}}$)}",
            handler: async Task<IResult> (Customer? replacement, string id, NorthwindDb db) =>
            {
                if (replacement is null)
                {
                    return TypedResults.BadRequest("Replacement customer is null.");
                }

                // Normalize the IDs to uppercase.
                id = id.ToUpper();
                replacement.CustomerId = replacement.CustomerId.ToUpper();

                if (replacement.CustomerId != id)
                {
                    return TypedResults.BadRequest("The customer ID in the URL does not match the customer ID in the body.");
                }

                Customer? existing = await db.Customers.FindAsync(id);
                if (existing is null)
                {
                    return TypedResults.NotFound();
                }

                db.Entry(existing).CurrentValues.SetValues(replacement);
                int affected = await db.SaveChangesAsync();

                return affected == 1
                    ? TypedResults.NoContent()
                    : TypedResults.BadRequest("Failed to update customer.");
            });


        // DELETE: /customers/[id]
        app.MapDelete(
            pattern: "/customers/{id:regex(^[A-Za-z]{{5}}$)}",
            handler: async Task<IResult> (string id, NorthwindDb db) =>
            {
                if (id == "bad")
                {
                    ProblemDetails problemDetails = new()
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Type = "https://localhost:5131/customers/failed-to-delete",
                        Title = $"Customer ID {id} found but failed to delete.",
                        Detail = "More details like Company Name, Country and so on.",

                    };
                    return TypedResults.Problem(problemDetails);
                }
                
                id = id.ToUpper(); // Normalize to uppercase.

                Customer? existing = await db.Customers.FindAsync(id);
                if (existing is null)
                {
                    return TypedResults.NotFound(); // 404 Resource not found.
                }

                db.Customers.Remove(existing);
                int affected = await db.SaveChangesAsync();

                if (affected == 1)
                {
                    return TypedResults.NoContent(); // 204 No content.
                }
                else
                {
                    return TypedResults.BadRequest($"Customer {id} was found but failed to delete.");
                }
            });



    }


}
