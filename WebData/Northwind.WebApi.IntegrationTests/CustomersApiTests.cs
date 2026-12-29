using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Northwind.EntityModels;


namespace Northwind.WebApi.IntegrationTests;

public sealed class CustomersApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetCustomers_ReturnsOkAndCustomers()
    {
        // Act
        HttpResponseMessage response = await _client.GetAsync(
            "/customers",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Customer[]? customers = await response.Content
            .ReadFromJsonAsync<Customer[]>(TestContext.Current.CancellationToken);

        Assert.NotNull(customers);
        Assert.NotEmpty(customers);
    }

    [Fact]
    public async Task GetCustomersInCountry_ReturnsMatchingCustomers()
    {
        // Arrange
        const string country = "Germany";

        // Act
        HttpResponseMessage response = await _client.GetAsync(
            $"/customers/in/{country}",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Customer[]? customers = await response.Content
            .ReadFromJsonAsync<Customer[]>(TestContext.Current.CancellationToken);

        Assert.NotNull(customers);
        Assert.NotEmpty(customers);
        Assert.All(customers, c => Assert.Equal(country, c.Country));
    }

    [Fact]
    public async Task GetCustomerById_WithValidId_ReturnsOkAndCustomer()
    {
        // Arrange (lowercase to also verify your id.ToUpper() normalization)
        const string id = "alfki";

        // Act
        HttpResponseMessage response = await _client.GetAsync(
            $"/customers/{id}",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Customer? customer = await response.Content
            .ReadFromJsonAsync<Customer>(TestContext.Current.CancellationToken);

        Assert.NotNull(customer);
        Assert.Equal("ALFKI", customer.CustomerId);
    }

    [Fact]
    public async Task GetCustomerById_WithUnknownId_ReturnsNotFound()
    {
        // Arrange (5 letters to pass the route regex constraint)
        const string id = "ZZZZZ";

        // Act
        HttpResponseMessage response = await _client.GetAsync(
            $"/customers/{id}",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
