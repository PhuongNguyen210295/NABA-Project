using System.Security.Cryptography;
using System.Text;

namespace BlogAPI.Middleware
{
    /// <summary>
    /// Rejects any request that does not send the configured key in the "ApiKey" header.
    /// </summary>
    public class ApiKeyMiddleware
    {
        private const string ApiKeyName = "ApiKey";
        private readonly RequestDelegate _next;

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
        {
            if (!context.Request.Headers.TryGetValue(ApiKeyName, out var extractedApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("API key was not provided.");
                return;
            }

            var apiKey = configuration.GetValue<string>(ApiKeyName);
            if (string.IsNullOrEmpty(apiKey) || !KeysMatch(apiKey, extractedApiKey.ToString()))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized client.");
                return;
            }

            await _next(context);
        }

        // Compares in constant time so the key can't be guessed from response timing.
        private static bool KeysMatch(string expected, string actual) =>
            CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(actual));
    }
}
