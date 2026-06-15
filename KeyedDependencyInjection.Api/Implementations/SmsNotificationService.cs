using KeyedDependencyInjection.Api.ServicesInterfaces;

namespace KeyedDependencyInjection.Api.Implementations;

public sealed class SmsNotificationService : INotificationService
{
    public string ProviderName => "sms";

    public string SendNotification() => "Notification sent using SMS provider";
}