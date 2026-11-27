using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Services.Clinic.Commands;
using Xunit;

namespace ClinicDirectory_API.Test.Services.Clinic.Commands;

public class AddClinicCommandValidatorTests
{
    private static AddClinicRequest ValidRequest() => new()
    {
        ClinicCode = "CL9999",
        Name = "Klinik Test",
        ClinicType = "GP",
        Address = "1 Jalan Test",
        City = "Ampang",
        State = "Selangor",
        Postcode = "68000",
        Phone = "03-9213 0103",
        PanelSince = new DateOnly(2024, 1, 15)
    };

    private static AddClinicCommand Command(AddClinicRequest r) => new(r);

    [Fact]
    public void Accepts_a_fully_valid_request()
    {
        var result = new AddClinicCommandValidator().Validate(Command(ValidRequest()));
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("123")]   
    [InlineData("123456")] 
    [InlineData("1234a")]  
    public void Rejects_postcodes_that_are_not_exactly_5_digits(string postcode)
    {
        var req = ValidRequest() with { Postcode = postcode };
        var result = new AddClinicCommandValidator().Validate(Command(req));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Postcode"));
    }

    [Theory]
    [InlineData("Cardiology")] 
    [InlineData("")]        
    public void Rejects_clinic_types_outside_the_allowed_list(string type)
    {
        var req = ValidRequest() with { ClinicType = type };
        var result = new AddClinicCommandValidator().Validate(Command(req));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ClinicType"));
    }

    [Theory]
    [InlineData("Singapore")]  
    [InlineData("")]
    public void Rejects_states_outside_the_allowed_list(string state)
    {
        var req = ValidRequest() with { State = state };
        var result = new AddClinicCommandValidator().Validate(Command(req));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("State"));
    }

    [Fact]
    public void Rejects_a_phone_number_that_cannot_be_malaysian()
    {
        var req = ValidRequest() with { Phone = "abc" };
        var result = new AddClinicCommandValidator().Validate(Command(req));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Phone"));
    }

    [Fact]
    public void Rejects_an_empty_name()
    {
        var req = ValidRequest() with { Name = "" };
        var result = new AddClinicCommandValidator().Validate(Command(req));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Name"));
    }
}