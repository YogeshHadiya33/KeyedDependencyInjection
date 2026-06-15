using KeyedDependencyInjection.Api.ServicesInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyedDependencyInjection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DynamicKeyedController(IServiceProvider serviceProvider) : ControllerBase
{
    private static readonly HashSet<string> ValidProviders = ["email", "sms", "push"];

    [HttpGet("send")]
    public IActionResult Send([FromQuery] string provider)
    {
        if (string.IsNullOrWhiteSpace(provider))
        {
            return BadRequest(new { error = "Provider is required. Use one of: email, sms, push." });
        }

        var normalizedProvider = provider.Trim().ToLowerInvariant();

        if (!ValidProviders.Contains(normalizedProvider))
        {
            return BadRequest(new { error = $"Invalid provider '{provider}'. Use one of: email, sms, push." });
        }

        var service = serviceProvider.GetRequiredKeyedService<INotificationService>(normalizedProvider);

        return Ok(new { provider = normalizedProvider, message = service.SendNotification() });
    }
}