using Microsoft.Extensions.Logging.ApplicationInsights;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using WebAPI.BusinessLogicLayer.DI;
using WebAPI.Controllers.Middleware;
using WebAPI.DataAccessLayer.DI;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Azure.Extensions.AspNetCore.Configuration.Secrets;

var builder = WebApplication.CreateBuilder(args);
// Add Azure Key Vault
var keyVaultUrl = builder.Configuration["KeyVault:Url"]; 

builder.Configuration.AddAzureKeyVault(
    new Uri(keyVaultUrl),
    new DefaultAzureCredential()
);

try
{
    var client = new SecretClient(new Uri(keyVaultUrl), new DefaultAzureCredential());
    KeyVaultSecret secret = client.GetSecret("ConnectionStrings--DefaultConnection");
    Console.WriteLine($"Secret value: {secret.Value}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error connecting to Key Vault: {ex.Message}");
}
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
// Define the CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularAllowOrigin",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Your Angular URL
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Required if sending cookies/auth headers
        });
});
// Add services to the container.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
//registering DI for different layers
builder.Services.AddDataAccessLayer();
builder.Services.AddBusinessLogicLayer();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// 1. Get the string from the configuration (which now includes Key Vault)
var aiConnectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];

// 2. Add the services and explicitly pass the string
builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = aiConnectionString; // <--- ADD THIS LINE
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

app.UseCors("AngularAllowOrigin"); 

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
