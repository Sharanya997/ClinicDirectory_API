using System.Security.Claims;

namespace ClinicDirectory_API.Services;

public interface ITokenService
{
    int? GetCurrentUserId();
}

public class TokenService : ITokenService
{
    private readonly IHttpContextAccessor _httpContext;

    public TokenService(IHttpContextAccessor httpContext) => _httpContext = httpContext;

    public int? GetCurrentUserId()
    {
        var claim = _httpContext.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        return int.TryParse(claim?.Value, out var id) ? id : null;
    }
}