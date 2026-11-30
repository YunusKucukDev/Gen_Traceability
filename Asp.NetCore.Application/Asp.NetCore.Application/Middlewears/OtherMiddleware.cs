namespace Asp.NetCore.Application.Middlewears
{
    public class OtherMiddleware(RequestDelegate next)
    {
        public async Task Invoke(HttpContext context , ILogger<OtherMiddleware> logger)
        {
            var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault();

            NLog.ScopeContext.PushProperty("CorrelationId", correlationId);
            logger.LogDebug("othermiddleware log");

            await next(context);
        }
    }
}
