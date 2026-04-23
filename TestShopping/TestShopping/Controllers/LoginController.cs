using Microsoft.AspNetCore.Mvc;
using TestShopping.Abstractions;

namespace TestShopping.Controllers;

[ApiController]
[Route("[action]")]
public class LoginController() : ControllerBase
{
    [HttpGet]
    public ActionResult Login(string username, string password)
    {
        try
        {
            if (username == "Admin" && password == "PASS")
            {
                Response.Cookies.Append("Admin", "Pass", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddHours(2)
                });
                return Ok(new { Message = "ورود با دسترسی ادمین موفق بود!" });
            }
            return BadRequest(new { Message = "شما ادمین نیستی"});
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}