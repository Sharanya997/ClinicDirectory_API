using System.Text.RegularExpressions;

namespace ClinicDirectory_API.Utils;

public static class PhoneNormalizer
{
    // Returns normalized phone (60XXXXXXXXX) or null if invalid
    public static string? Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;

        // Strip everything except digits and leading +
        var digits = Regex.Replace(input.Trim(), @"[^\d+]", "");
        var hasPlus = digits.StartsWith("+");
        if (hasPlus) digits = digits[1..];

        // Must start with 60 (Malaysia) or 0 (local)
        if (digits.StartsWith("60"))
            return digits.Length >= 10 ? digits : null;
        if (digits.StartsWith("0"))
            return "60" + digits[1..];
        return null;
    }
}