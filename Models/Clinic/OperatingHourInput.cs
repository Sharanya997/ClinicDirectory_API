namespace ClinicDirectory_API.Models.Clinic;

public record OperatingHourInput
{
    public int DayOfWeek { get; init; }
    public TimeOnly? OpenTime { get; init; }
    public TimeOnly? CloseTime { get; init; }
    public bool Is24Hours { get; init; }
}