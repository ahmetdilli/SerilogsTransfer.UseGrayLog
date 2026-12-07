using Mapster;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Sinks.Graylog;
using Serilog.Sinks.Graylog.Core.Transport;
using SerilogsTransfer.UseGrayLog.API.Dtos;
using SerilogsTransfer.UseGrayLog.API.ExceptionHandler;
using SerilogsTransfer.UseGrayLog.API.Models;
using SerilogsTransfer.UseGrayLog.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Serilog Configuration
var grayLogSection = builder.Configuration.GetSection("GrayLog");

Serilog.Debugging.SelfLog.Enable(message =>
{
    Console.WriteLine($"SERILOG INTERNAL ERROR: {message}");
});

builder.Logging.ClearProviders();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Verbose()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "GraylogApi")
    .WriteTo.Console()
    .WriteTo.Graylog(new GraylogSinkOptions
    {
        HostnameOrAddress = grayLogSection["HostnameOrAddress"],
        Port = grayLogSection.GetValue<int>("Port"),
        TransportType = grayLogSection.GetValue<TransportType>("TransportType"),
        MinimumLogEventLevel = Serilog.Events.LogEventLevel.Verbose
    })
    .CreateLogger();

builder.Host.UseSerilog();
//

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

builder.Services.AddScoped<ProductDataService>();

//Mapster Model mapping config ayarý:
TypeAdapterConfig<ProductDto, Product>.NewConfig()
    .Map(dest => dest.ProductName, src => $"Adý: {src.ProductName} => Stok Sayýsý: {src.Stock}")
    .Map(dest => dest.CreateDate, src => DateTime.Now); // Varsa oluþturma tarihi

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Application Lifecycle
try
{
    Log.Information("Graylog API application starting");

    // Uygulama burada çalýþmaya devam eder.
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    // Yalnýzca uygulama kapatýlýrken logger kapatýlýr.
    Log.CloseAndFlush();
}
