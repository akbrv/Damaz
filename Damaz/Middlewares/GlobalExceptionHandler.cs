using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Damaz.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Xətanı loglara (Serilog vasitəsilə fayla) yazırıq
            _logger.LogError(exception, "Gözlənilməz xəta baş verdi: {Message}", exception.Message);

            // İstifadəçiyə qaytarılacaq təhlükəsiz və standart xəta mesajı
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Server Xətası",
                Detail = "Gözlənilməz bir xəta baş verdi. Zəhmət olmasa daha sonra yenidən cəhd edin."
            };

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}