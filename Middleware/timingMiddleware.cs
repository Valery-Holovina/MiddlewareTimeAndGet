using System.Diagnostics;

public class TimingMiddleware
{
    private readonly RequestDelegate _next;

    public TimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {


        if (context.Request.Path == "/favicon.ico")
    {
        await _next(context);
        return;
    }

        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

         Console.WriteLine(
            $"Request {context.Request.Method} {context.Request.Path} " +
            $"took {stopwatch.ElapsedMilliseconds} ms"
        );
    }
}