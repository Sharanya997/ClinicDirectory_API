using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Repositories;
using ClinicDirectory_API.Rules;
using MediatR;

namespace ClinicDirectory_API.Services.Clinic.Queries;

public record GetOpenNowQuery(string? State, DateTime? AtLocal)
    : IRequest<ResultModel<List<ClinicListItem>>>;

internal class GetOpenNowQueryHandler
    : IRequestHandler<GetOpenNowQuery, ResultModel<List<ClinicListItem>>>
{
    private readonly IClinicRepository _repo;
    public GetOpenNowQueryHandler(IClinicRepository repo) => _repo = repo;

    public async Task<ResultModel<List<ClinicListItem>>> Handle(
        GetOpenNowQuery request, CancellationToken ct)
    {
        var local = request.AtLocal ?? DateTime.UtcNow.AddHours(8);
        var candidates = await _repo.GetActiveClinicsWithHoursAsync(request.State, ct);

        var open = candidates
            .Where(c => ClinicOpenRule.IsOpen(c.OperatingHours, local))
            .Select(c => new ClinicListItem
            {
                ClinicId = c.ClinicId,
                ClinicCode = c.ClinicCode,
                Name = c.Name,
                ClinicType = c.ClinicType,
                State = c.State,
                City = c.City,
                Phone = c.Phone,
                RecStatus = c.RecStatus
            })
            .ToList();

        return new ResultModel<List<ClinicListItem>> { Result = open };
    }
}