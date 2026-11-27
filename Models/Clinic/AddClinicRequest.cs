namespace ClinicDirectory_API.Models.Clinic;

public record AddClinicRequest
{
    public string ClinicCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string ClinicType { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string Postcode { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public DateOnly? PanelSince { get; init; }
}