
using System.Text.RegularExpressions;

namespace ClinicDirectory_API.Utils;

public static class PhoneNormalizer
{
    public static string? Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var digits = Regex.Replace(input.Trim(), @"\D", "");

        if (digits.StartsWith("0"))
            digits = "60" + digits[1..];

        if (!digits.StartsWith("60"))
            return null;

        if (digits.Length < 10 || digits.Length > 12)
            return null;

        return digits;
    }
}
