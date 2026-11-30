using Microsoft.EntityFrameworkCore;

namespace ClinicDirectory_API.Entities.Contexts;

public class ClinicDbContext : DbContext
{
    public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

    public DbSet<ClinicMst> Clinics => Set<ClinicMst>();
    public DbSet<ClinicOperatingHourTxn> OperatingHours => Set<ClinicOperatingHourTxn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClinicMst>(e =>
        {
            e.ToTable("tblClinicMst");
            e.HasKey(x => x.ClinicId);
            e.Property(x => x.ClinicId).HasColumnName("ClinicId");
            e.Property(x => x.ClinicCode).HasMaxLength(20).IsRequired();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.ClinicType).HasMaxLength(20).IsRequired();
            e.Property(x => x.Address).HasMaxLength(500).IsRequired();
            e.Property(x => x.City).HasMaxLength(100).IsRequired();
            e.Property(x => x.State).HasMaxLength(50).IsRequired();
            e.Property(x => x.Postcode).HasMaxLength(5).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            e.Property(x => x.PanelSince).HasColumnType("date");
            e.Property(x => x.RecStatus).HasMaxLength(1).IsRequired();
            e.Property(x => x.CreateDate).HasDefaultValueSql("SYSUTCDATETIME()");
        });

        modelBuilder.Entity<ClinicOperatingHourTxn>(e =>
        {
            e.ToTable("tblClinicOperatingHourTxn");
            e.HasKey(x => x.OperatingHourId);
            e.Property(x => x.OperatingHourId).HasColumnName("OperatingHourId");
            e.Property(x => x.ClinicId).HasColumnName("ClinicId");
            e.Property(x => x.DayOfWeek).HasColumnType("tinyint");
            e.Property(x => x.OpenTime).HasColumnType("time");
            e.Property(x => x.CloseTime).HasColumnType("time");
            e.Property(x => x.Is24Hours).HasColumnName("Is24Hours");
            e.Property(x => x.RecStatus).HasMaxLength(1).IsRequired();
            e.HasOne<ClinicMst>().WithMany(c => c.OperatingHours).HasForeignKey(x => x.ClinicId);
        });
    }
}