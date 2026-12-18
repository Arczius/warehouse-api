namespace CargoHub.Security;

using Services.Access;
using Microsoft.Extensions.Primitives;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAccessService accessService)
    {
        string[] segments = context.Request.Path.Value!
            .Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (segments.Length < 3 || segments[0] != "api")
        {
            await _next(context);
            return;
        }

        context.Request.Headers.TryGetValue("api", out var key);

        Console.WriteLine($"API key header received: {!StringValues.IsNullOrEmpty(key)}");
        Console.WriteLine($"API key length: {key.ToString().Length}");
        var result = await accessService.CheckAsync(key, segments[2], context.Request.Method);

        if (result == AccessResult.Unauthorized)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        if (result == AccessResult.Forbidden)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next(context);
    }
}
