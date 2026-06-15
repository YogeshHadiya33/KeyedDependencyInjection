using KeyedDependencyInjection.Api.ServicesInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyedDependencyInjection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class KeyedController(
    [FromKeyedServices("email")] INotificationService emailNotificationService,
    [FromKeyedServices("sms")] INotificationService smsNotificationService,
    [FromKeyedServices("push")] INotificationService pushNotificationService) : ControllerBase
{
    [HttpGet("email")]
    public IActionResult Email() => Ok(new
    {
        provider = "email",
        message = emailNotificationService.SendNotification()
    });

    [HttpGet("sms")]
    public IActionResult Sms() => Ok(new
    {
        provider = "sms",
        message = smsNotificationService.SendNotification()
    });

    [HttpGet("push")]
    public IActionResult Push() => Ok(new
    {
        provider = "push",
        message = pushNotificationService.SendNotification()
    });
}