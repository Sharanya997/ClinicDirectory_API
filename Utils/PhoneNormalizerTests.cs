using ClinicDirectory_API.Utils;
using Xunit;

namespace ClinicDirectory_API.Test.Utils;

public class PhoneNormalizerTests
{
    [Theory]
    // Same number written three different ways must normalize to one stored form.
    [InlineData("03-9213 0103", "60392130103")]
    [InlineData("+603 9213 0103", "60392130103")]
    [InlineData("0392130103", "60392130103")]
    [InlineData("  03 9213 0103  ", "60392130103")] // surrounding whitespace
    [InlineData("60123456789", "60123456789")]      // already normalized
    public void Normalizes_malaysian_numbers_to_country_code_and_digits(
        string input, string expected)
    {
        // Why tested: failures here are silent. A wrong number is stored,
        // the member can't be called back, and no error is raised anywhere.
        Assert.Equal(expected, PhoneNormalizer.Normalize(input));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("+1 555 0100")]   // not Malaysian
    [InlineData("12345")]          // too short
    public void Rejects_inputs_that_cannot_be_malaysian_numbers(string input)
    {
        // Decision: reject, never guess. A guessed number is worse than no number.
        Assert.Null(PhoneNormalizer.Normalize(input));
    }
}