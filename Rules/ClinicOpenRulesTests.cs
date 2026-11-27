using ClinicDirectory_API.Entities;
using ClinicDirectory_API.Rules;
using Xunit;

namespace ClinicDirectory_API.Test.Rules;

public class ClinicOpenRuleTests
{
    private static ClinicOperatingHourTxn Hour(
        byte day, string? open, string? close, bool is24h = false)
        => new()
        {
            DayOfWeek = day,
            OpenTime = open is null ? null : TimeOnly.Parse(open),
            CloseTime = close is null ? null : TimeOnly.Parse(close),
            Is24Hours = is24h,
            RecStatus = "A"
        };

    [Fact]
    public void A_24_hour_clinic_is_always_open()
    {
        var hours = new[] { Hour(3, null, null, is24h: true) };
        var wednesday3am = new DateTime(2026, 11, 25, 3, 0, 0);

        Assert.True(ClinicOpenRule.IsOpen(hours, wednesday3am));
    }

    [Fact]
    public void A_day_with_no_hours_is_closed()
    {
        var hours = new[] { Hour(2, "09:00", "17:00") }; // Tuesday only
        var monday10am = new DateTime(2026, 11, 23, 10, 0, 0);

        Assert.False(ClinicOpenRule.IsOpen(hours, monday10am));
    }

    [Fact]
    public void A_normal_weekday_is_open_inside_its_window()
    {
        var hours = new[] { Hour(3, "09:00", "17:00") };
        var wednesdayNoon = new DateTime(2026, 11, 25, 12, 0, 0);

        Assert.True(ClinicOpenRule.IsOpen(hours, wednesdayNoon));
    }

    [Fact]
    public void The_exact_opening_minute_counts_as_open()
    {
        var hours = new[] { Hour(3, "09:00", "17:00") };
        var wednesday9am = new DateTime(2026, 11, 25, 9, 0, 0);

        Assert.True(ClinicOpenRule.IsOpen(hours, wednesday9am));
    }

    [Fact]
    public void The_exact_closing_minute_counts_as_closed()
    {
        var hours = new[] { Hour(3, "09:00", "17:00") };
        var wednesday5pm = new DateTime(2026, 11, 25, 17, 0, 0);

        Assert.False(ClinicOpenRule.IsOpen(hours, wednesday5pm));
    }

    [Fact]
    public void A_clinic_that_crosses_midnight_is_open_after_midnight()
    {
        var hours = new[] { Hour(5, "18:00", "02:00") };
        var saturday1am = new DateTime(2026, 11, 28, 1, 0, 0);

        Assert.True(ClinicOpenRule.IsOpen(hours, saturday1am));
    }

    [Fact]
    public void A_clinic_that_crosses_midnight_is_closed_after_its_close_time()
    {
        var hours = new[] { Hour(5, "18:00", "02:00") };
        var saturday3am = new DateTime(2026, 11, 28, 3, 0, 0);

        Assert.False(ClinicOpenRule.IsOpen(hours, saturday3am));
    }

    [Fact]
    public void A_deactivated_hour_row_is_ignored()
    {
        // Soft-deleted rows (RecStatus = "D") must not count as open.
        var inactive = Hour(3, "09:00", "17:00");
        inactive.RecStatus = "D";
        var hours = new[] { inactive };
        var wednesdayNoon = new DateTime(2026, 11, 25, 12, 0, 0);

        Assert.False(ClinicOpenRule.IsOpen(hours, wednesdayNoon));
    }
}