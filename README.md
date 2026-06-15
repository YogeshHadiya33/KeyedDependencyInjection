# KeyedDependencyInjection Demo (.NET 10 Web API)

## Project purpose

This project demonstrates **Keyed Dependency Injection** in ASP.NET Core using a simple notification scenario.

A single interface (`INotificationService`) has multiple implementations:

- `EmailNotificationService`
- `SmsNotificationService`
- `PushNotificationService`

The API shows both traditional and keyed resolution patterns side by side.

## Keyed DI overview

The app registers the same service interface with three keys:

- `email`
- `sms`
- `push`

It demonstrates:

- Traditional resolution with `IEnumerable<IReportFormatter>` and manual filtering (different example domain for clarity)
- Constructor injection with `[FromKeyedServices(...)]`
- Runtime resolution with `IServiceProvider.GetRequiredKeyedService(...)`

## Available endpoints

### Traditional (manual filtering)

- `GET /api/traditional/report?format=pdf`
- `GET /api/traditional/report?format=html`
- `GET /api/traditional/report?format=markdown`

### Keyed (constructor injection)

- `GET /api/keyed/email`
- `GET /api/keyed/sms`
- `GET /api/keyed/push`

### Dynamic keyed (runtime resolution)

- `GET /api/dynamickeyed/send?provider=email`
- `GET /api/dynamickeyed/send?provider=sms`
- `GET /api/dynamickeyed/send?provider=push`

Swagger UI is available at `/swagger` in Development.

## How to run

From the solution root:

```bash
dotnet restore
dotnet run --project KeyedDependencyInjection.Api
```

Then open:

- `https://localhost:xxxx/swagger`

(Use the URL shown in the console output.)

## Example requests

```bash
curl "https://localhost:xxxx/api/traditional/report?format=pdf"
curl "https://localhost:xxxx/api/keyed/sms"
curl "https://localhost:xxxx/api/dynamickeyed/send?provider=push"
```
