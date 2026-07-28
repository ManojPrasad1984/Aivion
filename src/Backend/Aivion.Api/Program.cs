using Aivion.Abstractions.AI;
using Aivion.Abstractions.Modules;
using Aivion.Application;
using Aivion.Contracts.AI;
using Aivion.Contracts.Health;
using Aivion.Infrastructure;
using Aivion.Shared;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration).WriteTo.Console());
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddSignalR();
builder.Services.AddResponseCompression();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
builder.Services.AddOpenTelemetry().WithTracing(tracing => tracing.AddAspNetCoreInstrumentation().AddConsoleExporter()).WithMetrics(metrics => metrics.AddAspNetCoreInstrumentation().AddConsoleExporter());
builder.Services.AddAivionApplication();
builder.Services.AddAivionInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseResponseCompression();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.MapHealthChecks("/health");
app.MapGet("/api/health", () => Results.Ok(new HealthResponse("Healthy", AivionConstants.ServiceName, DateTimeOffset.UtcNow))).WithName("GetHealth");
app.MapGet("/api/modules", async (IPlatformModuleCatalog catalog, CancellationToken cancellationToken) => Results.Ok(await catalog.GetModulesAsync(cancellationToken))).WithName("GetModules");
app.MapPost("/api/ai/chat", async (ChatRequest request, IChatCompletionService chatCompletionService, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message) || request.Message.Length > 32_000 || request.Instructions?.Length > 8_000)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [nameof(request.Message)] = ["Message is required and must not exceed 32,000 characters."],
        });
    }

    try
    {
        var completion = await chatCompletionService.CompleteAsync(new ChatCompletionRequest(request.Message, request.Instructions), cancellationToken);
        return Results.Ok(new ChatResponse(completion.ResponseId, completion.Model, completion.Text));
    }
    catch (AiProviderUnavailableException exception)
    {
        return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "AI provider unavailable", detail: exception.Message);
    }
}).WithName("CreateChatCompletion");
app.MapHub<PlatformHub>("/hubs/platform");

await app.RunAsync();

/// <summary>
/// SignalR hub for platform notifications.
/// </summary>
public sealed class PlatformHub : Microsoft.AspNetCore.SignalR.Hub
{
}

/// <summary>
/// API program entry point for integration testing.
/// </summary>
public partial class Program
{
}
