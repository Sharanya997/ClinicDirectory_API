using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Repositories;
using ClinicDirectory_API.Services;
using MediatR;

namespace ClinicDirectory_API.Services.Clinic.Commands;

public record DeactivateClinicCommand(int Id) : IRequest<ResultModel<bool>>;

internal class DeactivateClinicCommandHandler
    : IRequestHandler<DeactivateClinicCommand, ResultModel<bool>>
{
    private readonly IClinicRepository _repo;
    private readonly ITokenService _token;

    public DeactivateClinicCommandHandler(IClinicRepository repo, ITokenService token)
    {
        _repo = repo;
        _token = token;
    }

    public async Task<ResultModel<bool>> Handle(DeactivateClinicCommand command, CancellationToken ct)
    {
        var ok = await _repo.DeactivateClinicAsync(command.Id, _token.GetCurrentUserId(), ct);
        if (!ok)
        {
            return new ResultModel<bool>
            {
                IsSuccess = false,
                StatusCode = 404,
                Remark = $"Clinic {command.Id} not found or already inactive."
            };
        }
        return new ResultModel<bool> { Result = true };
    }
}