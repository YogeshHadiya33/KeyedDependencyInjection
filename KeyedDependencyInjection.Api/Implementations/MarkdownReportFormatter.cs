using KeyedDependencyInjection.Api.ServicesInterfaces;

namespace KeyedDependencyInjection.Api.Implementations;

public sealed class MarkdownReportFormatter : IReportFormatter
{
    public string Format => "markdown";

    public string GenerateReport() => "Report generated in Markdown format";
}