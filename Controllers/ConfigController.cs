using Microsoft.AspNetCore.Mvc;

namespace MTCaptcha.Demo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfigController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public ConfigController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var siteKey = _configuration["MTCaptcha:SiteKey"] ?? "";
        return Ok(new { siteKey });
    }
}

