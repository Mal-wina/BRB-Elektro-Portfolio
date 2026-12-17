using System.ComponentModel.DataAnnotations;
using BRBelektro.DTOs;
using Xunit;

namespace BRBelektro.Tests.Validation;

public class InquiryRequestDtoTests
{
    // Helper method for creating a valid inquiry
    private InquiryRequestDto CreateValidInquiry()
    {
        return new InquiryRequestDto
        {
            Name = "Test Customer",
            Epost = "test@example.com",
            Telefon = 91234567,
            Dato = new DateOnly(2026, 12, 6),
            Status = "Ny",
            Betaling = false,
            Beskrivelse = "Test inquiry"
        };
    }

    // Helper method for validating an inquiry
    private List<ValidationResult> Validate(InquiryRequestDto inquiry)
    {
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(
            inquiry,
            new ValidationContext(inquiry),
            results,
            validateAllProperties: true
        );

        return results;
    }

    // Valid inquiry
    [Fact]
    public void ValidInquiry_ShouldPassValidation()
    {
        var inquiry = CreateValidInquiry();

        var results = Validate(inquiry);

        Assert.Empty(results);
    }

    // Empty or whitespace name
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyName_ShouldFailValidation(string name)
    {
        var inquiry = CreateValidInquiry();
        inquiry.Name = name;

        var results = Validate(inquiry);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(inquiry.Name)));
    }

    // Invalid email address
    [Theory]
    [InlineData("")]
    [InlineData("invalidemail")]
    [InlineData("test@")]
    public void InvalidEmail_ShouldFailValidation(string email)
    {
        var inquiry = CreateValidInquiry();
        inquiry.Epost = email;

        var results = Validate(inquiry);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(inquiry.Epost)));
    }

    // Invalid phone number
    [Theory]
    [InlineData(123)]
    [InlineData(-12345678)]
    [InlineData(123456789)]
    public void InvalidPhone_ShouldFailValidation(int phone)
    {
        var inquiry = CreateValidInquiry();
        inquiry.Telefon = phone;

        var results = Validate(inquiry);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(inquiry.Telefon)));
    }

    // Invalid inquiry status
    [Theory]
    [InlineData("Invalid")]
    [InlineData("Deleted")]
    [InlineData("")]
    public void InvalidStatus_ShouldFailValidation(string status)
    {
        var inquiry = CreateValidInquiry();
        inquiry.Status = status;

        var results = Validate(inquiry);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(inquiry.Status)));
    }

    // Description exceeds maximum length
    [Fact]
    public void LongDescription_ShouldFailValidation()
    {
        var inquiry = CreateValidInquiry();
        inquiry.Beskrivelse = new string('a', 3001);

        var results = Validate(inquiry);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(inquiry.Beskrivelse)));
    }

    // Name exceeds maximum length
    [Fact]
    public void LongName_ShouldFailValidation()
    {
        var inquiry = CreateValidInquiry();
        inquiry.Name = new string('a', 101);

        var results = Validate(inquiry);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(inquiry.Name)));
    }

    // Optional fields can be null
    [Fact]
    public void OptionalFields_ShouldAllowNull()
    {
        var inquiry = CreateValidInquiry();

        inquiry.Telefon = null;
        inquiry.Dato = null;
        inquiry.Beskrivelse = null;

        var results = Validate(inquiry);

        Assert.Empty(results);
    }
}