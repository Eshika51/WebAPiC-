using eCommerce.Api.Models;
using ECommerce.Api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductsController(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet]
    public async Task<ActionResult<List<Product>>> Get()
    {
        var products = await _productRepository.GetAllAsync();

        if(products.Count > 0)
        {
            return Ok(products);
        }

        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> Get(int id)
    {
        var products = await _productRepository.GetDetailsAsync(id);

        if (products != null)
        {
            return Ok(products);
        }

        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Product>> Post(Product product)
    {
        int result = await _productRepository.InsertAsync(product);

        if(result > 0)
        {
            return CreatedAtAction("Get", product.ProductId, product);
        }

        return BadRequest();
    }


    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult> Put(Product product)
    {
        int result = await _productRepository.UpdateAsync(product);

        if (result > 0)
        {
            return NoContent();
        }

        return BadRequest();
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        int result = await _productRepository.DeleteAsync(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound();
    }
}
