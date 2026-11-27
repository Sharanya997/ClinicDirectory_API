using ClinicDirectory_API.Entities;
using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Repositories;
using ClinicDirectory_API.Services;
using FluentValidation;
using MediatR;

namespace ClinicDirectory_API.Services.Clinic.Commands;

public record ReplaceOperatingHoursCommand(int ClinicId, List<OperatingHourInput> Hours)
    : IRequest<ResultModel<bool>>;

internal class ReplaceOperatingHoursCommandHandler
    : IRequestHandler<ReplaceOperatingHoursCommand, ResultModel<bool>>
{
    private readonly IClinicRepository _repo;
    private readonly ITokenService _token;

    public ReplaceOperatingHoursCommandHandler(IClinicRepository repo, ITokenService token)
    {
        _repo = repo;
        _token = token;
    }

    public async Task<ResultModel<bool>> Handle(ReplaceOperatingHoursCommand command, CancellationToken ct)
    {
        // Verify the clinic exists before touching hours
        var clinic = await _repo.GetClinicByIdAsync(command.ClinicId, ct);
        if (clinic == null)
        {
            return new ResultModel<bool>
            {
                IsSuccess = false,
                StatusCode = 404,
                Remark = $"Clinic {command.ClinicId} not found."
            };
        }

        var entities = command.Hours.Select(h => new ClinicOperatingHourTxn
        {
            DayOfWeek = (byte)h.DayOfWeek,
            OpenTime = h.Is24Hours ? null : h.OpenTime,
            CloseTime = h.Is24Hours ? null : h.CloseTime,
            Is24Hours = h.Is24Hours
        }).ToList();

        await _repo.ReplaceOperatingHoursAsync(command.ClinicId, entities, _token.GetCurrentUserId(), ct);
        return new ResultModel<bool> { Result = true };
    }
}

internal class ReplaceOperatingHoursCommandValidator : AbstractValidator<ReplaceOperatingHoursCommand>
{
    public ReplaceOperatingHoursCommandValidator()
    {
        RuleFor(x => x.ClinicId).GreaterThan(0);

        RuleFor(x => x.Hours).NotNull();

        RuleForEach(x => x.Hours).ChildRules(h =>
        {
            h.RuleFor(x => x.DayOfWeek).InclusiveBetween(0, 6);

            // Open and close must both be present unless 24 hours
            h.RuleFor(x => x)
                .Must(x => x.Is24Hours || (x.OpenTime.HasValue && x.CloseTime.HasValue))
                .WithMessage("Open and close times are required unless the clinic is 24 hours.");

            // If not 24h, close must differ from open
            h.RuleFor(x => x)
                .Must(x => x.Is24Hours || x.OpenTime != x.CloseTime)
                .WithMessage("Open and close times must differ.");
        });

        // At most one active row per day per clinic (the incoming list)
        RuleFor(x => x.Hours)
            .Must(list => list.Select(h => h.DayOfWeek).Distinct().Count() == list.Count)
            .WithMessage("Only one entry per day is allowed.");
    }
}