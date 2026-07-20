using System.Net.Http.Json;

public class ProductService
{
    private readonly HttpClient http;

    public ProductService(HttpClient http)
    {
        this.http=http;
    }

    public async Task<List<Product>> GetProducts()
    {
        return await http.GetFromJsonAsync<List<Product>>
        ("https://localhost:5001/api/products")
        ?? new();
    }

    public async Task Add(Product p)
    {
        await http.PostAsJsonAsync(
            "https://localhost:5001/api/products",
            p);
    }

    public async Task Delete(int id)
    {
        await http.DeleteAsync(
            $"https://localhost:5001/api/products/{id}");
    }
}