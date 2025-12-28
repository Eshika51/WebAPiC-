using eCommerce.Api.Models;
using ECommerce.Api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartsController : ControllerBase
{
    private readonly ICommonRepository<Cart> _cartRepository;

    public CartsController(ICommonRepository<Cart> cartRepository)
    {
        _cartRepository = cartRepository;
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet]
    public async Task<ActionResult<List<Cart>>> Get()
    {
        var carts = await _cartRepository.GetAllAsync();

        if (carts.Count > 0)
        {
            return Ok(carts);
        }

        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cart>> Get(int id)
    {
        var carts = await _cartRepository.GetDetailsAsync(id);

        if (carts != null)
        {
            return Ok(carts);
        }

        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Cart>> Post(Cart cart)
    {
        int result = await _cartRepository.InsertAsync(cart);

        if (result > 0)
        {
            return CreatedAtAction("Get", cart.CartId, cart);
        }

        return BadRequest();
    }


    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult> Put(Cart cart)
    {
        int result = await _cartRepository.UpdateAsync(cart);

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
        int result = await _cartRepository.DeleteAsync(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound();
    }
}
