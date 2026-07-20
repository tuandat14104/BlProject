using Microsoft.AspNetCore.Mvc;
using Server.Data;
using Server.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(ProductRepository.Products);
    }

    [HttpPost]
    public IActionResult Add(Product product)
    {
        ProductRepository.Products.Add(product);

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product =
            ProductRepository.Products.FirstOrDefault(x=>x.Id==id);

        if(product==null)
            return NotFound();

        ProductRepository.Products.Remove(product);

        return Ok();
    }
}