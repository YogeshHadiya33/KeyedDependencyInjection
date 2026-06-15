using KeyedDependencyInjection.Api.ServicesInterfaces;

namespace KeyedDependencyInjection.Api.Implementations;

public sealed class EmailNotificationService : INotificationService
{
    public string ProviderName => "email";

    public string SendNotification() => "Notification sent using Email provider";
}