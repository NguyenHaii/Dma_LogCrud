using NewsApi.Services;
using Serilog;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/newsapi-.log", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddSingleton<NewsRepository>();
builder.Services.AddControllers();

var app = builder.Build();

// Thêm Prometheus endpoint
app.UseHttpMetrics();
app.MapMetrics(); // /metrics endpoint cho Prometheus

app.MapControllers();
app.Run();
