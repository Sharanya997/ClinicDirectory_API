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
        services.AddDbContext<ClinicDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")),
            ServiceLifetime.Transient);

        services.AddScoped<IClinicRepository, ClinicRepository>();

        services.AddHttpContextAccessor();
        services.AddScoped<ITokenService, TokenService>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        var signingKeysSection = configuration.GetSection(
            "Authentication:Schemes:emas-auth:SigningKeys"
        );

        var signingKeyEntries = signingKeysSection.GetChildren()
            .Select(section => new
            {
                Value = section["Value"],
                Issuer = section["Issuer"]
            })
            .Where(key =>
                !string.IsNullOrEmpty(key.Value) &&
                !string.IsNullOrEmpty(key.Issuer))
            .ToList();

        if (!signingKeyEntries.Any())
        {
            throw new InvalidOperationException(
                "No emas-auth signing keys were found."
            );
        }

        var signingKeys = signingKeyEntries
            .Select(key => new SymmetricSecurityKey(
                Convert.FromBase64String(key.Value!)
            ))
            .ToList();

        var validIssuers = signingKeyEntries
            .Select(key => key.Issuer!)
            .Distinct()
            .ToArray();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "emas-auth";
            options.DefaultChallengeScheme = "emas-auth";
        })
        .AddJwtBearer("emas-auth", options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuers = validIssuers,
                ValidAudience = "ClinicDirectory",

                IssuerSigningKeys = signingKeys,

                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization();

        return services;
    }
}