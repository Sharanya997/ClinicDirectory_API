using System.Diagnostics;
using ClinicDirectory_API.Models.Clinic;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ClinicDirectory_API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (exception is ValidationException ve)
        {
            var errors = ve.Errors.Select(e => e.ErrorMessage).ToList();

            _logger.LogWarning("Validation failed for {Path}: {Errors}",
                httpContext.Request.Path, string.Join("; ", errors));

            httpContext.Response.StatusCode = 400;
            await httpContext.Response.WriteAsJsonAsync(new ResultModel<List<string>>
            {
                IsSuccess = false,
                StatusCode = 400,
                Remark = "Validation failed.",
                TraceId = traceId,
                Result = errors
            }, ct);
            return true;
        }

        if (exception is UnauthorizedAccessException)
        {
            _logger.LogWarning("Unauthorized access on {Path}", httpContext.Request.Path);

            httpContext.Response.StatusCode = 401;
            await httpContext.Response.WriteAsJsonAsync(new ResultModel
            {
                IsSuccess = false,
                StatusCode = 401,
                Remark = "Unauthorized.",
                TraceId = traceId
            }, ct);
            return true;
        }

        // Unexpected: log the full exception, return a generic 500 envelope.
        _logger.LogError(exception, "Unhandled exception on {Path}", httpContext.Request.Path);

        httpContext.Response.StatusCode = 500;
        await httpContext.Response.WriteAsJsonAsync(new ResultModel
        {
            IsSuccess = false,
            StatusCode = 500,
            Remark = "An unexpected error occurred. Please contact support with the trace id.",
            TraceId = traceId
        }, ct);
        return true;
    }
}