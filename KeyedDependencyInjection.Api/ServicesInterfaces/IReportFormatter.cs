namespace KeyedDependencyInjection.Api.ServicesInterfaces;

public interface IReportFormatter
{
    string Format { get; }

    string GenerateReport();
}