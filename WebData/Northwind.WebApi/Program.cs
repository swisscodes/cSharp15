using System.ComponentModel.DataAnnotations;
using Northwind.EntityModels; // To use AddNorthwindDb method.


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation(); // <-- Enables DataAnnotation validation
builder.Services.AddNorthwindDb();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast/{days:int}",
    ([Range(1, 14)] int days = 5) => GetWeatherForecast(days))
    .WithName("GetWeatherForecast");

app.MapCustomers();

app.Run();


public partial class Program
{
}
