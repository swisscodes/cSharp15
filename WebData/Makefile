# Tell make these are commands, not filenames
.PHONY: run watch build restore clean start

# Variables for easy reuse
BLAZOR_SERVER := Northwind.Blazor/Northwind.Blazor
BLAZOR_CLIENT := Northwind.Blazor/Northwind.Blazor.Client
SOLUTION := WebData.slnx

# Run the Blazor app with HTTPS
run:
	dotnet run --project $(BLAZOR_SERVER) --launch-profile https

# Run with hot reload while editing .razor / C# files
watch:
	dotnet watch --project $(BLAZOR_SERVER) --launch-profile https

# Build the entire solution
build:
	dotnet build $(SOLUTION)

# Restore NuGet packages centrally
restore:
	dotnet restore $(SOLUTION)

# Clean build outputs
clean:
	dotnet clean $(SOLUTION)