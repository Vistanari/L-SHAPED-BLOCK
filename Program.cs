using LShapedBlockVolume;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Render and most PaaS hosts inject a PORT environment variable.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    app.Urls.Add($"http://0.0.0.0:{port}");
}

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/volume", (LBlockInput input) =>
{
    var result = VolumeCalculator.Compute(input);
    return result.IsValid
        ? Results.Ok(result)
        : Results.BadRequest(result);
});

app.MapFallbackToFile("index.html");

app.Run();
