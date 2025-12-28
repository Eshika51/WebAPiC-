using eCommerce.Api.Models;
using ECommerce.Api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartDetailsController : ControllerBase
{
    private readonly ICommonRepository<CartDetail> _cartDetailRepository;

    public CartDetailsController(ICommonRepository<CartDetail> cartDetailRepository)
    {
        _cartDetailRepository = cartDetailRepository;
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet]
    public async Task<ActionResult<List<CartDetail>>> Get()
    {
        var carts = await _cartDetailRepository.GetAllAsync();

        if (carts.Count > 0)
        {
            return Ok(carts);
        }

        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CartDetail>> Get(int id)
    {
        var cartDetails = await _cartDetailRepository.GetDetailsAsync(id);

        if (cartDetails != null)
        {
            return Ok(cartDetails);
        }

        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<CartDetail>> Post(CartDetail cartDetail)
    {
        int result = await _cartDetailRepository.InsertAsync(cartDetail);

        if (result > 0)
        {
            return CreatedAtAction("Get", cartDetail.CartId, cartDetail);
        }

        return BadRequest();
    }


    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult> Put(CartDetail cartDetail)
    {
        int result = await _cartDetailRepository.UpdateAsync(cartDetail);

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
        int result = await _cartDetailRepository.DeleteAsync(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound();
    }
}
