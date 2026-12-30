var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(
                "http://localhost:5251",
                "https://localhost:7212")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();

Product[] products =
[
    new(1, "Portátil", 1200.50m, 25, new Category(101, "Electrónica")),
    new(2, "Auriculares", 50.00m, 100, new Category(102, "Accesorios"))
];

app.MapGet("/api/productlist", () => TypedResults.Ok(products))
    .WithName("GetProductList")
    .WithSummary("Returns the InventoryHub product list");

app.Run();

public record Category(int Id, string Name);
public record Product(int Id, string Name, decimal Price, int Stock, Category Category);
