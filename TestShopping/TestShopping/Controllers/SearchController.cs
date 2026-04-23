using Microsoft.AspNetCore.Mvc;
using TestShopping.Abstractions;

namespace TestShopping.Controllers;

[ApiController]
[Route("[action]")]
public class SearchController(ISearchService searchService) : ControllerBase
{
    [HttpGet]
    public ActionResult GetAllProductTypes()
    {
        try
        {
            var result = searchService.GetProductTypes();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet]
    public ActionResult GetAllProducts()
    {
        try
        {
            var result = searchService.GetProducts();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet]
    public ActionResult GetProductByType(Guid productTypeId)
    {
        try
        {
            var result = searchService.GetProductsByType(productTypeId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet]
    public ActionResult GetProductBySearch(Guid productTypeId, string searchTerm)
    {
        try
        {
            var result = searchService.GetProductsBySearch(productTypeId, searchTerm);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}