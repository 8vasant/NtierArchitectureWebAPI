using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace WebAPI.Controllers.Middleware
{
    public class CustomExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public CustomExceptionMiddleware(
            RequestDelegate next,
            ILogger<CustomExceptionMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext); // Execute the rest of the pipeline (e.g., Routing, Controllers)
            }
            catch (Exception ex)
            {
                // The exception is caught here. Log it and handle the response.
                _logger.LogError( "Custom Middleware caught an unhandled exception: {Message}"+ ex);
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {          
            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // Default to 500

            // Create a basic ProblemDetails object
            var problemDetails = new ProblemDetails
            {
                Title = "Server Error",
                Status = context.Response.StatusCode,
                Detail = "An unexpected fault occurred."
            };

            // --- Custom Exception Mapping Logic ---
            switch (exception)
            {
                // Example: Map a security exception to 403 Forbidden
                case UnauthorizedAccessException:
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    problemDetails.Status = context.Response.StatusCode;
                    problemDetails.Title = "Access Forbidden";
                    problemDetails.Detail = "You do not have permission to access this resource.";
                    break;

                // Example: Map a custom business logic exception to 400 Bad Request
                // case InvalidInputException ex: 
                //     context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                //     problemDetails.Status = context.Response.StatusCode;
                //     problemDetails.Title = "Invalid Request Data";
                //     problemDetails.Detail = ex.Message;
                //     break;

                // Default 500 handler
                default:
                    if (_env.IsDevelopment())
                    {
                        // Only expose internal details in Development
                        problemDetails.Detail = exception.Message;
                    }
                    break;
            }

            // Write the ProblemDetails object to the response body
            context.Response.StatusCode = problemDetails.Status.Value;
            return context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}