using Microsoft.AspNetCore.Builder;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

#region Nlog Setup

builder.Logging.ClearProviders();
builder.Host.UseNLog();

#endregion

var app = builder.Build();

app.UseMiddleware<Asp.NetCore.Application.Middlewears.CorrelationIdMiddlewear>();
app.UseMiddleware<Asp.NetCore.Application.Middlewears.OtherMiddleware>();


app.MapGet("/", (HttpContext context,ILogger<Program> logger) =>
{
    var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault();

    NLog.ScopeContext.PushProperty("CorrelationId", correlationId);
    logger.LogDebug("Minimal API log ");

});

app.Run();
