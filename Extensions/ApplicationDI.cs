using System.Reflection;
using System.Text;
using ClinicDirectory_API.Entities.Contexts;
using ClinicDirectory_API.Middleware;
using ClinicDirectory_API.Repositories;
using ClinicDirectory_API.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ClinicDirectory_API.Extensions;

public static class ApplicationDI
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // --- Database: registered as Transient, following Pulse convention ---
        services.AddDbContext<ClinicDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")),
            ServiceLifetime.Transient);

        // --- Repositories (Scoped) ---
        services.AddScoped<IClinicRepository, ClinicRepository>();

        // --- Token service ---
        services.AddHttpContextAccessor();
        services.AddScoped<ITokenService, TokenService>();

        // --- MediatR + Behaviors (order: Logging first, Validation second) ---
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        // --- FluentValidation assembly scan ---
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // --- Global exception handler ---
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        // --- JWT: scheme named emas-auth ---
        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is missing.");
        services.AddAuthentication()
            .AddJwtBearer("emas-auth", options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();

        return services;
    }
}