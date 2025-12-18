using Microsoft.Extensions.Logging.ApplicationInsights;
using WebAPI.BusinessLogicLayer.DI;
using WebAPI.Controllers.Middleware;
using WebAPI.DataAccessLayer.DI;

var builder = WebApplication.CreateBuilder(args);
// **TEMPORARY DEBUGGING CODE**
var connectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("CRITICAL: AI Connection string is NULL or EMPTY.");
}
else
{
    Console.WriteLine($"DEBUG: AI Connection String Read: {connectionString.Substring(0, 30)}...");
}
// **END TEMPORARY DEBUGGING CODE**

// Add services to the container.
//registering DI for different layers
builder.Services.AddDataAccessLayer();
builder.Services.AddBusinessLogicLayer();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//1.Add Application Insights Services
builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.EnableAdaptiveSampling = true;
});
// Logging dont use this
//builder.Logging.ClearProviders();
//builder.Logging.AddConsole();
builder.Logging.AddFilter<ApplicationInsightsLoggerProvider>(
    category: "",
    level: LogLevel.Information
);
builder.Logging.AddFilter<ApplicationInsightsLoggerProvider>(
    category: "Microsoft.AspNetCore",
    level: LogLevel.Warning
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}
//requestreponselogmiddleware
app.UseMiddleware<RequestResponseLoggingMiddleware>();
// Register the Custom Middleware here to wrap all subsequent logic
app.UseMiddleware<CustomExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
