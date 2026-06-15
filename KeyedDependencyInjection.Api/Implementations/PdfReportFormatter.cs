using KeyedDependencyInjection.Api.ServicesInterfaces;

namespace KeyedDependencyInjection.Api.Implementations;

public sealed class PdfReportFormatter : IReportFormatter
{
    public string Format => "pdf";

    public string GenerateReport() => "Report generated in PDF format";
}