using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Repositories;
using MediatR;

namespace ClinicDirectory_API.Services.Clinic.Queries;

public record GetClinicByIdQuery(int Id) : IRequest<ResultModel<ClinicDetailModel>>;

internal class GetClinicByIdQueryHandler
    : IRequestHandler<GetClinicByIdQuery, ResultModel<ClinicDetailModel>>
{
    private readonly IClinicRepository _repo;

    public GetClinicByIdQueryHandler(IClinicRepository repo) => _repo = repo;

    public async Task<ResultModel<ClinicDetailModel>> Handle(
        GetClinicByIdQuery request, CancellationToken ct)
    {
        var clinic = await _repo.GetClinicByIdAsync(request.Id, ct);
        if (clinic == null)
        {
            return new ResultModel<ClinicDetailModel>
            {
                IsSuccess = false,
                StatusCode = 404,
                Remark = $"Clinic {request.Id} not found."
            };
        }
        return new ResultModel<ClinicDetailModel> { Result = clinic };
    }
}