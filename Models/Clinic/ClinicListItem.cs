namespace ClinicDirectory_API.Models.Clinic;

public record ClinicListItem
{
    public int ClinicId { get; init; }
    public string ClinicCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string ClinicType { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string RecStatus { get; init; } = string.Empty;
}
