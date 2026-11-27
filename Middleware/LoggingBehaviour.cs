using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ClinicDirectory_API.Middleware;

public class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    private static readonly string[] RedactedFields =
    {
        "password", "token", "secret", "apikey", "authorization", "ic", "icnumber"
    };

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        => _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var name = typeof(TRequest).Name;

        if (request is ISensitivePayload)
        {
            _logger.LogInformation("Handling sensitive message {MessageType}", name);
            var sensitiveResult = await next();
            _logger.LogInformation("Handled sensitive message {MessageType}", name);
            return sensitiveResult;
        }

        var requestJson = SafeSerialize(request);
        _logger.LogInformation("Handling {MessageType} {@Request}", name, requestJson);

        var response = await next();

        var responseJson = SafeSerialize(response);
        _logger.LogInformation("Handled {MessageType} {@Response}", name, responseJson);

        return response;
    }

    private static string SafeSerialize(object? value)
    {
        if (value is null) return "null";
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = false,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };
            var raw = JsonSerializer.Serialize(value, options);

            // Crude but effective redaction for known sensitive field names.
            foreach (var field in RedactedFields)
            {
                raw = System.Text.RegularExpressions.Regex.Replace(
                    raw,
                    $"\"{field}\"\\s*:\\s*\"[^\"]*\"",
                    $"\"{field}\":\"***\"",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }
            return raw;
        }
        catch
        {
            return "<unserializable>";
        }
    }
}

public interface ISensitivePayload { }