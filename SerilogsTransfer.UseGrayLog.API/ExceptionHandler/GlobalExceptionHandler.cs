using Microsoft.AspNetCore.Diagnostics;
using SerilogsTransfer.UseGrayLog.API.Models.Common;

namespace SerilogsTransfer.UseGrayLog.API.ExceptionHandler
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var traceId = httpContext.TraceIdentifier;

            // Exception Log
            _logger.LogError(exception,
                traceId,
                httpContext.Request.Path,
                httpContext.Request.Method
                );

            var errorResponse = new ErrorResponse
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = exception.Message,
                TraceId = traceId,
                Timestamp = DateTime.UtcNow
            };

            httpContext.Response.StatusCode = errorResponse.StatusCode;

            await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);

            return true; //Kullanıcıya hata detaylarını açıkça dönemeyiz güvenlik açığı
        }
    }
}
