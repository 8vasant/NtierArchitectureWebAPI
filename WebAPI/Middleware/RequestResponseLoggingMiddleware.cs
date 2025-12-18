using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace WebAPI.Controllers.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // --- 1. Log Request ---
            var request = await FormatRequest(context.Request);
            _logger.LogInformation("HTTP Request: {RequestLog}", request);

            // --- 2. Capture Response ---

            // Create a backup of the original response body stream
            var originalBodyStream = context.Response.Body;
            // Create a new memory stream to temporarily hold the response body
            using var responseBody = new MemoryStream();

            try
            {            

                // Replace the original stream with our memory stream
                context.Response.Body = responseBody;

                // Pass execution to the next middleware (and eventually the Controller)
                await _next(context);
              
            }
            finally
            {
                // --- 3. Log Response ---

                // Reset the stream position to the beginning to read the content
                context.Response.Body.Seek(0, SeekOrigin.Begin);

                // Read the content from the temporary stream
                var response = await FormatResponse(context.Response);
                _logger.LogInformation("HTTP Response: {ResponseLog}", response);

                // Copy the contents of the memory stream back to the original response body 
                // so the client can receive it.
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
                context.Response.Body = originalBodyStream;

            }
        }

        // --- Helper Methods ---

        private async Task<string> FormatRequest(HttpRequest request)
        {
            // Allows the stream to be reread (required for logging)
            request.EnableBuffering();

            // Read the request body
            var buffer = new byte[request.ContentLength ?? 0];
            await request.Body.ReadAsync(buffer.AsMemory(0, buffer.Length));
            var bodyAsText = Encoding.UTF8.GetString(buffer);

            // Reset the stream position so the Controller can read it later
            request.Body.Seek(0, SeekOrigin.Begin);

            return $"Method: {request.Method}, Path: {request.Path}, Query: {request.QueryString}, Body: {bodyAsText}";
        }

        private async Task<string> FormatResponse(HttpResponse response)
        {
            // Read the response body from the memory stream
            var text = await new StreamReader(response.Body).ReadToEndAsync();

            return $"Status: {response.StatusCode}, Body: {text}";
        }
    }
}