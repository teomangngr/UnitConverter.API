using System.Text.Json;
using Microsoft.Extensions.Options;
using Prometheus;
using UnitConverter.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<StudentOptions>(builder.Configuration.GetSection("Student"));

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    options.JsonWriterOptions = new JsonWriterOptions { Indented = false };
});

var app = builder.Build();

app.UseHttpMetrics();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/health", (IOptions<StudentOptions> student, ILoggerFactory logs) =>
{
    var log = logs.CreateLogger("Health");
    log.LogInformation("Saglik kontrolu tamam. Uygulama ayakta. Ogrenci={StudentId}", student.Value.Id);
    return Results.Ok(new
    {
        status = "Healthy",
        application = "unit-converter",
        student = student.Value.Name,
        studentId = student.Value.Id
    });
});

app.MapGet("/api/units", () => Results.Ok(new { units = ConversionService.AllUnits() }));

app.MapGet("/api/convert", (
    double value,
    string from,
    string to,
    IOptions<StudentOptions> student,
    ILoggerFactory logs) =>
{
    var log = logs.CreateLogger("Convert");
    try
    {
        var result = ConversionService.Convert(value, from, to);
        log.LogInformation(
            "Donusum basarili. {Value} {From} -> {Result} {To}. Ogrenci={StudentId}",
            value, from, result, to, student.Value.Id);
        return Results.Ok(new
        {
            value,
            from,
            to,
            result,
            student = student.Value.Name,
            studentId = student.Value.Id
        });
    }
    catch (ArgumentException ex)
    {
        log.LogWarning(ex, "Gecersiz donusum. value={Value} from={From} to={To}", value, from, to);
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        log.LogError(ex, "Donusum sirasinda beklenmeyen hata. value={Value} from={From} to={To}", value, from, to);
        return Results.Problem("Donusum yapilamadi.");
    }
});

app.MapGet("/api/demo-error", (ILoggerFactory logs, IOptions<StudentOptions> student) =>
{
    var log = logs.CreateLogger("DemoError");
    log.LogError("Kasitli demo hatasi. Ogrenci={StudentId} bu satiri log ekraninda filtreleyebilir.", student.Value.Id);
    return Results.Problem(title: "Demo error", detail: "Bu endpoint bilerek 500 doner.", statusCode: 500);
});

app.MapMetrics();
app.Run();
