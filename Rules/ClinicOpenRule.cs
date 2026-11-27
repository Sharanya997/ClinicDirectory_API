using ClinicDirectory_API.Entities;

namespace ClinicDirectory_API.Rules;

public static class ClinicOpenRule
{
    public static bool IsOpen(IEnumerable<ClinicOperatingHourTxn> hours, DateTime localNow)
    {
        // Find today's active hours and yesterday's active hours (to catch cross-midnight)
        var todayDow = (byte)localNow.DayOfWeek;
        var yesterdayDow = (byte)((todayDow + 6) % 7);  // Sun(0) -> Sat(6)

        var today = hours.FirstOrDefault(h => h.DayOfWeek == todayDow && h.RecStatus == "A");
        if (today != null)
        {
            if (today.Is24Hours) return true;
            if (today.OpenTime.HasValue && today.CloseTime.HasValue)
            {
                var open = today.OpenTime.Value;
                var close = today.CloseTime.Value;
                if (close > open) // normal day
                {
                    var t = TimeOnly.FromDateTime(localNow);
                    return t >= open && t < close; // exact open = open, exact close = closed
                }
            }
        }

        // Check yesterday's cross-midnight window
        var yest = hours.FirstOrDefault(h => h.DayOfWeek == yesterdayDow && h.RecStatus == "A");
        if (yest != null && !yest.Is24Hours && yest.OpenTime.HasValue && yest.CloseTime.HasValue)
        {
            if (yest.CloseTime.Value < yest.OpenTime.Value) // cross-midnight
            {
                var t = TimeOnly.FromDateTime(localNow);
                return t < yest.CloseTime.Value; // still inside yesterday's overnight window
            }
        }

        return false;
    }
}