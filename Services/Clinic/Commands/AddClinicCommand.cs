using ClinicDirectory_API.Entities;
using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Repositories;
using ClinicDirectory_API.Services;
using ClinicDirectory_API.Utils;
using FluentValidation;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ClinicDirectory_API.Services.Clinic.Commands;

public record AddClinicCommand(AddClinicRequest Request)
    : IRequest<ResultModel<int>>;

internal class AddClinicCommandHandler
    : IRequestHandler<AddClinicCommand, ResultModel<int>>
{
    private readonly IClinicRepository _repo;
    private readonly ITokenService _token;

    public AddClinicCommandHandler(IClinicRepository repo, ITokenService token)
    {
        _repo = repo;
        _token = token;
    }

    public async Task<ResultModel<int>> Handle(AddClinicCommand command, CancellationToken ct)
    {
        var req = command.Request;

        var entity = new ClinicMst
        {
            ClinicCode = req.ClinicCode.Trim(),
            Name = req.Name.Trim(),
            ClinicType = req.ClinicType,
            Address = req.Address.Trim(),
            City = req.City.Trim(),
            State = req.State,
            Postcode = req.Postcode.Trim(),
            Phone = PhoneNormalizer.Normalize(req.Phone)!, // validator already checked it
            PanelSince = req.PanelSince,
            RecStatus = "A",
            CreateUserId = _token.GetCurrentUserId(),
            CreateDate = DateTime.UtcNow
        };

        try
        {
            var id = await _repo.AddClinicAsync(entity, ct);
            return new ResultModel<int> { Result = id, StatusCode = 201 };
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sql
                  && (sql.Number == 2627 || sql.Number == 2601))
        {
            // 2627 = unique constraint violation
            // 2601 = duplicate key in a unique index
            return new ResultModel<int>
            {
                IsSuccess = false,
                StatusCode = 409,
                Remark = $"Clinic code '{req.ClinicCode}' already exists."
            };
        }
    }
}

public class AddClinicCommandValidator : AbstractValidator<AddClinicCommand>
{
    private static readonly string[] AllowedTypes = { "GP", "Specialist", "Dental", "Hospital" };

    private static readonly string[] AllowedStates =
    {
        "Johor", "Kedah", "Kelantan", "Melaka", "Negeri Sembilan",
        "Pahang", "Perak", "Perlis", "Pulau Pinang", "Sabah",
        "Sarawak", "Selangor", "Terengganu",
        "Kuala Lumpur", "Labuan", "Putrajaya"
    };

    public AddClinicCommandValidator()
    {
        RuleFor(x => x.Request.ClinicCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.ClinicType).NotEmpty()
            .Must(t => AllowedTypes.Contains(t)).WithMessage("Invalid clinic type.");
        RuleFor(x => x.Request.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.State).NotEmpty()
            .Must(s => AllowedStates.Contains(s)).WithMessage("Invalid state.");
        RuleFor(x => x.Request.Postcode).NotEmpty()
            .Matches(@"^\d{5}$").WithMessage("Postcode must be exactly 5 digits.");
        RuleFor(x => x.Request.Phone).NotEmpty()
            .Must(p => PhoneNormalizer.Normalize(p) is not null)
            .WithMessage("Phone is not a valid Malaysian number.");
    }
}