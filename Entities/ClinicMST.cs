namespace ClinicDirectory_API.Entities;

public partial class ClinicMst
{
    public int ClinicId { get; set; }
    public string ClinicCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string ClinicType { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Postcode { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly? PanelSince { get; set; }
    public string RecStatus { get; set; } = "A";
    public int? CreateUserId { get; set; }
    public DateTime CreateDate { get; set; }
    public int? ModifyUserId { get; set; }
    public DateTime? ModifyDate { get; set; }
    public List<ClinicOperatingHourTxn> OperatingHours { get; set; } = new();
}