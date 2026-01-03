using Microsoft.AspNetCore.Mvc;
using MTCaptcha.NetCore.Interfaces;

namespace MTCaptcha.Demo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CaptchaController : ControllerBase
{
    private readonly IMTCaptchaService _captchaService;
    private readonly ILogger<CaptchaController> _logger;

    public CaptchaController(IMTCaptchaService captchaService, ILogger<CaptchaController> logger)
    {
        _captchaService = captchaService;
        _logger = logger;
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Token))
        {
            return BadRequest(new { success = false, error = "Token is required" });
        }

        _logger.LogInformation("Verifying MTCaptcha token");

        var result = await _captchaService.VerifyCheckTokenAsync(request.Token);

        if (result.Success)
        {
            _logger.LogInformation("MTCaptcha token verified successfully");
            return Ok(new 
            { 
                success = true, 
                message = "Token verified successfully",
                response = result
            });
        }

        _logger.LogWarning("MTCaptcha token verification failed: {Error}", result.Error);
        return BadRequest(new
        {
            success = false,
            error = result.Error,
            failCodes = result.FailCodes,
            failCodeMessages = result.FailCodeMessages,
            response = result
        });
    }
}

public class VerifyRequest
{
    public string Token { get; set; } = string.Empty;
}

