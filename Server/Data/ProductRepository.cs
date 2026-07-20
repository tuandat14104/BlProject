using Server.Models;

namespace Server.Data;

public static class ProductRepository
{
    public static List<Product> Products = new()
    {
        new()
        {
            Id=1,
            Name="Laptop",
            Price=1200
        },
        new()
        {
            Id=2,
            Name="Keyboard",
            Price=90
        },
        new()
        {
            Id=3,
            Name="Mouse",
            Price=30
        }
    };
}