namespace ClientApp.Models;

public sealed record Category(int Id, string Name);

public sealed record Product(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    Category Category);
