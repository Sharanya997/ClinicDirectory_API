using ClinicDirectory_API.Entities;
using ClinicDirectory_API.Entities.Contexts;
using ClinicDirectory_API.Models.Clinic;
using Microsoft.EntityFrameworkCore;

namespace ClinicDirectory_API.Repositories;

public class ClinicRepository : IClinicRepository
{
    private readonly ClinicDbContext _db;

    public ClinicRepository(ClinicDbContext db) => _db = db;

    public async Task<(List<ClinicListItem> Items, int TotalCount)> GetClinicsAsync(
        string? search, string? state, string? clinicType, string? status,
        int page, int pageSize, CancellationToken ct)
    {
        var query = _db.Clinics.AsNoTracking().AsQueryable();

        query = status switch
        {
            "inactive" => query.Where(c => c.RecStatus == "D"),
            "all" => query,
            _ => query.Where(c => c.RecStatus == "A")
        };

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search) || c.ClinicCode.Contains(search));

        if (!string.IsNullOrWhiteSpace(state))
            query = query.Where(c => c.State == state);

        if (!string.IsNullOrWhiteSpace(clinicType))
            query = query.Where(c => c.ClinicType == clinicType);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<ClinicDetailModel?> GetClinicByIdAsync(int id, CancellationToken ct)
    {
        var c = await _db.Clinics.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ClinicId == id && x.RecStatus == "A", ct);

        if (c == null) return null;

        var hours = await _db.OperatingHours.AsNoTracking()
            .Where(h => h.ClinicId == id && h.RecStatus == "A")
            .OrderBy(h => h.DayOfWeek)
            .Select(h => new OperatingHourModel
            {
                OperatingHourId = h.OperatingHourId,
                DayOfWeek = h.DayOfWeek,
                OpenTime = h.OpenTime,
                CloseTime = h.CloseTime,
                Is24Hours = h.Is24Hours
            })
            .ToListAsync(ct);

        return new ClinicDetailModel
        {
            ClinicId = c.ClinicId,
            ClinicCode = c.ClinicCode,
            Name = c.Name,
            ClinicType = c.ClinicType,
            Address = c.Address,
            City = c.City,
            State = c.State,
            Postcode = c.Postcode,
            Phone = c.Phone,
            PanelSince = c.PanelSince,
            RecStatus = c.RecStatus,
            OperatingHours = hours
        };
    }

    public async Task<int> AddClinicAsync(ClinicMst clinic, CancellationToken ct)
    {
        _db.Clinics.Add(clinic);
        await _db.SaveChangesAsync(ct);
        return clinic.ClinicId;
    }

    public async Task<bool> UpdateClinicAsync(int id, ClinicMst updated, CancellationToken ct)
    {
        var existing = await _db.Clinics.FirstOrDefaultAsync(c => c.ClinicId == id && c.RecStatus == "A", ct);
        if (existing == null) return false;

        existing.Name = updated.Name;
        existing.ClinicType = updated.ClinicType;
        existing.Address = updated.Address;
        existing.City = updated.City;
        existing.State = updated.State;
        existing.Postcode = updated.Postcode;
        existing.Phone = updated.Phone;
        existing.PanelSince = updated.PanelSince;
        existing.ModifyUserId = updated.ModifyUserId;
        existing.ModifyDate = DateTime.UtcNow;

        Console.WriteLine($"Clinic ID: {existing.ClinicId}");
        Console.WriteLine($"Phone: {existing.Phone ?? "<NULL>"}");
        Console.WriteLine($"Entity State: {_db.Entry(existing).State}");

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeactivateClinicAsync(int id, int? userId, CancellationToken ct)
    {
        var affected = await _db.Clinics
            .Where(c => c.ClinicId == id && c.RecStatus == "A")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(c => c.RecStatus, "D")
                .SetProperty(c => c.ModifyUserId, userId)
                .SetProperty(c => c.ModifyDate, DateTime.UtcNow), ct);

        return affected > 0;
    }

    public async Task<bool> ReplaceOperatingHoursAsync(
        int clinicId, List<ClinicOperatingHourTxn> hours, int? userId, CancellationToken ct)
    {
       await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            await _db.OperatingHours
                .Where(h => h.ClinicId == clinicId && h.RecStatus == "A")
                .ExecuteUpdateAsync(s => s
                    .SetProperty(h => h.RecStatus, "D")
                    .SetProperty(h => h.ModifyUserId, userId)
                    .SetProperty(h => h.ModifyDate, DateTime.UtcNow), ct);

            foreach (var h in hours)
            {
                h.ClinicId = clinicId;
                h.CreateUserId = userId;
                h.CreateDate = DateTime.UtcNow;
                h.RecStatus = "A";
            }
            _db.OperatingHours.AddRange(hours);
            await _db.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
            return true;
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<List<ClinicMst>> GetActiveClinicsWithHoursAsync(string? state, CancellationToken ct)
    {
        var q = _db.Clinics.AsNoTracking().Where(c => c.RecStatus == "A");

        if (!string.IsNullOrWhiteSpace(state))
            q = q.Where(c => c.State == state);

        return await q.Include(c => c.OperatingHours).ToListAsync(ct);
    }
}