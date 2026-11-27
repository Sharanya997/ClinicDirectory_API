using ClinicDirectory_API.Entities;
using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Repositories;
using ClinicDirectory_API.Services;
using ClinicDirectory_API.Utils;
using FluentValidation;
using MediatR;

namespace ClinicDirectory_API.Services.Clinic.Commands;

public record UpdateClinicCommand(int Id, UpdateClinicRequest Request)
    : IRequest<ResultModel<bool>>;

internal class UpdateClinicCommandHandler
    : IRequestHandler<UpdateClinicCommand, ResultModel<bool>>
{
    private readonly IClinicRepository _repo;
    private readonly ITokenService _token;

    public UpdateClinicCommandHandler(IClinicRepository repo, ITokenService token)
    {
        _repo = repo;
        _token = token;
    }

    public async Task<ResultModel<bool>> Handle(UpdateClinicCommand command, CancellationToken ct)
    {
        var req = command.Request;
        var entity = new ClinicMst
        {
            Name = req.Name.Trim(),
            ClinicType = req.ClinicType,
            Address = req.Address.Trim(),
            City = req.City.Trim(),
            State = req.State,
            Postcode = req.Postcode.Trim(),
            Phone = PhoneNormalizer.Normalize(req.Phone)!,
            PanelSince = req.PanelSince,
            ModifyUserId = _token.GetCurrentUserId()
        };

        var ok = await _repo.UpdateClinicAsync(command.Id, entity, ct);
        if (!ok)
        {
            return new ResultModel<bool>
            {
                IsSuccess = false,
                StatusCode = 404,
                Remark = $"Clinic {command.Id} not found."
            };
        }
        return new ResultModel<bool> { Result = true };
    }
}

internal class UpdateClinicCommandValidator : AbstractValidator<UpdateClinicCommand>
{
    private static readonly string[] AllowedTypes = { "GP", "Specialist", "Dental", "Hospital" };

    private static readonly string[] AllowedStates =
    {
        "Johor", "Kedah", "Kelantan", "Melaka", "Negeri Sembilan",
        "Pahang", "Perak", "Perlis", "Pulau Pinang", "Sabah",
        "Sarawak", "Selangor", "Terengganu",
        "Kuala Lumpur", "Labuan", "Putrajaya"
    };

    public UpdateClinicCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.ClinicType).NotEmpty()
            .Must(t => AllowedTypes.Contains(t));
        RuleFor(x => x.Request.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.State).NotEmpty()
            .Must(s => AllowedStates.Contains(s));
        RuleFor(x => x.Request.Postcode).NotEmpty().Matches(@"^\d{5}$");
        RuleFor(x => x.Request.Phone).NotEmpty()
            .Must(p => PhoneNormalizer.Normalize(p) is not null);
    }
}