using KeyedDependencyInjection.Api.ServicesInterfaces;

namespace KeyedDependencyInjection.Api.Implementations;

public sealed class PushNotificationService : INotificationService
{
    public string ProviderName => "push";

    public string SendNotification() => "Notification sent using Push provider";
}