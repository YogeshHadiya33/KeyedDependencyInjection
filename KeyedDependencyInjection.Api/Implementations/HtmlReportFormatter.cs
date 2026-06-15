using KeyedDependencyInjection.Api.ServicesInterfaces;

namespace KeyedDependencyInjection.Api.Implementations;

public sealed class HtmlReportFormatter : IReportFormatter
{
    public string Format => "html";

    public string GenerateReport() => "Report generated in HTML format";
}