using ClinicDirectory_API.Entities;
using ClinicDirectory_API.Models.Clinic;

namespace ClinicDirectory_API.Repositories;

public interface IClinicRepository
{
    Task<(List<ClinicListItem> Items, int TotalCount)> GetClinicsAsync(
        string? search, string? state, string? clinicType, string? status,
        int page, int pageSize, CancellationToken ct);

    Task<ClinicDetailModel?> GetClinicByIdAsync(int id, CancellationToken ct);

    Task<int> AddClinicAsync(ClinicMst clinic, CancellationToken ct);
    Task<bool> UpdateClinicAsync(int id, ClinicMst updated, CancellationToken ct);
    Task<bool> DeactivateClinicAsync(int id, int? userId, CancellationToken ct);
    Task<bool> ReplaceOperatingHoursAsync(int clinicId, List<ClinicOperatingHourTxn> hours, int? userId, CancellationToken ct);

    Task<List<ClinicMst>> GetActiveClinicsWithHoursAsync(string? state, CancellationToken ct);
}