using Prometheus;
using SystemMonitoring.Collectors;
using SystemMonitoring.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddSingleton<ISocialAccountProvider, DemoSocialAccountProvider>();
builder.Services.AddHostedService<SocialMetricsHostedService>();

var app = builder.Build();

app.UseHttpMetrics();
app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Redirect("/metrics"));
app.MapMetrics();

app.Run();
