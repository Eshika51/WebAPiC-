using eCommerce.Api.Models;
using ECommerce.Api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoriesController(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet]
    public async Task<ActionResult<List<Category>>> Get()
    {
        var categories = await _categoryRepository.GetAllAsync();

        if(categories.Count > 0) 
        {
            return Ok(categories);
        }
        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> Get(int id)
    {
        var categories = await _categoryRepository.GetDetailsAsync(id);

        if (categories != null)
        {
            return Ok(categories);
        }
        return NotFound();
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Category>> Post(Category category)
    {
        if (ModelState.IsValid)
        {
            int result = await _categoryRepository.InsertAsync(category);

            if (result > 0)
            {
                return CreatedAtAction("Get", category.CategoryId, category);
            }
        }
        return BadRequest();
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut]
    public async Task<ActionResult> Put(Category category)
    {
        if (ModelState.IsValid)
        {
            int result = await _categoryRepository.UpdateAsync(category);

            if (result > 0)
            {
                return NoContent();
            }
        }

        return BadRequest();

    }


    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Category>> Delete(int id)
    {
        int result = await _categoryRepository.DeleteAsync(id);

        if (result > 0)
        {
            return NoContent();
        }
        return NotFound();
    }

}
