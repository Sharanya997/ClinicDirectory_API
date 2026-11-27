namespace ClinicDirectory_API.Entities;

public partial class ClinicOperatingHourTxn
{
    public int OperatingHourId { get; set; }
    public int ClinicId { get; set; }
    public byte DayOfWeek { get; set; }
    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }
    public bool Is24Hours { get; set; }
    public string RecStatus { get; set; } = "A";
    public int? CreateUserId { get; set; }
    public DateTime CreateDate { get; set; }
    public int? ModifyUserId { get; set; }
    public DateTime? ModifyDate { get; set; }
}