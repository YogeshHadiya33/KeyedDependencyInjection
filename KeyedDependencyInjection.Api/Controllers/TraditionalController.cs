using KeyedDependencyInjection.Api.ServicesInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyedDependencyInjection.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TraditionalController(IEnumerable<IReportFormatter> reportFormatters) : ControllerBase
{
    [HttpGet("report")]
    public IActionResult Report([FromQuery] string format)
    {
        if (string.IsNullOrWhiteSpace(format))
        {
            return BadRequest(new { error = "Format is required. Use one of: pdf, html, markdown." });
        }

        var formatter = reportFormatters.FirstOrDefault(x => x.Format.Equals(format, StringComparison.OrdinalIgnoreCase));

        if (formatter is null)
        {
            return BadRequest(new { error = $"Invalid format '{format}'. Use one of: pdf, html, markdown." });
        }

        return Ok(new { format = formatter.Format, message = formatter.GenerateReport() });
    }
}