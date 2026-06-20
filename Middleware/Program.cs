var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

// 1. Logging
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Path}");
    await next(context);
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});

// 2. Request time measure karo
app.Use(async (context, next) =>
{
    var start = DateTime.Now;
    await next(context);
    var time = DateTime.Now - start;
    Console.WriteLine($"Request laga: {time.TotalMilliseconds}ms");
});

// 3. Header add karo
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-App-Name", "BahtarZindagi");
    await next(context);
});

app.Run(async (context) =>
{
    await context.Response.WriteAsync("Hello Asim\n");
});
app.UseAuthentication();
app.UseAuthorization();

app.Run();
