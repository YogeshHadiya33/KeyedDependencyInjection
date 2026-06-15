namespace KeyedDependencyInjection.Api.ServicesInterfaces;

public interface INotificationService
{
    string ProviderName { get; }

    string SendNotification();
}