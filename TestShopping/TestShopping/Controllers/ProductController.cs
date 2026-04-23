using Microsoft.AspNetCore.Mvc;
using TestShopping.Abstractions;
using TestShopping.DTOs;

namespace TestShopping.Controllers;

[ApiController]
[Route("[action]")]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpPost]
    public ActionResult AddProductType(string name)
    {
        if (!(Request.Cookies.TryGetValue("Admin", out var value) && value == "PASS")) { return Unauthorized(); }
        try
        {
            var result = productService.AddProductType(name);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost]
    public ActionResult AddAttribute(AddAttributeRequest request)
    {
        if (!(Request.Cookies.TryGetValue("Admin", out var value) && value == "PASS")) { return Unauthorized(); }
        try
        {
            var result = productService.AddAttribute(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    
    [HttpGet]
    public ActionResult GetAttributes(Guid productTypeId)
    {
        if (!(Request.Cookies.TryGetValue("Admin", out var value) && value == "PASS")) { return Unauthorized(); }
        try
        {
            var result = productService.GetAttributes(productTypeId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost]
    public ActionResult AddProduct(AddProductRequest request)
    {
        if (!(Request.Cookies.TryGetValue("Admin", out var value) && value == "PASS")) { return Unauthorized(); }
        try
        {
            var result = productService.AddProduct(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}