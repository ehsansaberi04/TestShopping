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
        if (Request.Cookies["Admin"] != "PASS") { return Unauthorized(); }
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
        if (Request.Cookies["Admin"] != "PASS") { return Unauthorized(); }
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
        if (Request.Cookies["Admin"] != "PASS") { return Unauthorized(); }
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
        if (Request.Cookies["Admin"] != "PASS") { return Unauthorized(); }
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
    
 
    
    [HttpGet]
    public ActionResult GetProductById(Guid productId)
    {
        if (Request.Cookies["Admin"] != "PASS") { return Unauthorized(); }
        try
        {
            var result = productService.GetProductById(productId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost]
    public ActionResult AddProductAttributes(List<PAttrRequest> request)
    {
        if (Request.Cookies["Admin"] != "PASS") { return Unauthorized(); }
        try
        {
            var result = productService.AddProductAttributes(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}