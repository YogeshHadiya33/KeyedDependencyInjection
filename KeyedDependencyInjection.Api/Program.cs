using KeyedDependencyInjection.Api.Implementations;
using KeyedDependencyInjection.Api.ServicesInterfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddTransient<IReportFormatter, PdfReportFormatter>();
builder.Services.AddTransient<IReportFormatter, HtmlReportFormatter>();
builder.Services.AddTransient<IReportFormatter, MarkdownReportFormatter>();

builder.Services.AddKeyedTransient<INotificationService, EmailNotificationService>("email");
builder.Services.AddKeyedTransient<INotificationService, SmsNotificationService>("sms");
builder.Services.AddKeyedTransient<INotificationService, PushNotificationService>("push");

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
