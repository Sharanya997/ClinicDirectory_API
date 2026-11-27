using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Repositories;
using MediatR;

namespace ClinicDirectory_API.Services.Clinic.Queries;

public record GetClinicListQuery(
    string? Search, string? State, string? ClinicType, string? Status,
    int Page = 1, int PageSize = 10)
    : IRequest<PaginationResultModel<ClinicListItem>>;

internal class GetClinicListQueryHandler
    : IRequestHandler<GetClinicListQuery, PaginationResultModel<ClinicListItem>>
{
    private readonly IClinicRepository _repo;
    private readonly IConfiguration _config;

    public GetClinicListQueryHandler(IClinicRepository repo, IConfiguration config)
    {
        _repo = repo;
        _config = config;
    }

    public async Task<PaginationResultModel<ClinicListItem>> Handle(
        GetClinicListQuery request, CancellationToken ct)
    {
        var maxPageSize = _config.GetValue("ClinicSettings:MaxPageSize", 50);
        var pageSize = Math.Clamp(request.PageSize, 1, maxPageSize);
        var page = Math.Max(request.Page, 1);

        var (items, total) = await _repo.GetClinicsAsync(
            request.Search, request.State, request.ClinicType, request.Status,
            page, pageSize, ct);

        return new PaginationResultModel<ClinicListItem>
        {
            Result = items,          
            ResultCount = total
        };
    }
}