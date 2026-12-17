using System.ComponentModel.DataAnnotations;
using Xunit;

namespace BRBelektro.Tests.Validation;

public class ContactRequestTests
{
    private ContactRequest CreateValidRequest()
    {
        return new ContactRequest
        {
            Name = "Test Customer",
            Email = "test@example.com",
            PhoneNumber = 91234567,
            Message = "I need an electrician."
        };
    }

    private List<ValidationResult> Validate(ContactRequest request)
    {
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true
        );

        return results;
    }

    [Fact]
    public void ValidRequest_ShouldPassValidation()
    {
        var request = CreateValidRequest();

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public void InvalidName_ShouldFailValidation(string name)
    {
        var request = CreateValidRequest();
        request.Name = name;

        var results = Validate(request);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(request.Name)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalidemail")]
    [InlineData("test@")]
    public void InvalidEmail_ShouldFailValidation(string email)
    {
        var request = CreateValidRequest();
        request.Email = email;

        var results = Validate(request);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(request.Email)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(123)]
    [InlineData(-91234567)]
    [InlineData(123456789)]
    public void InvalidPhone_ShouldFailValidation(int phone)
    {
        var request = CreateValidRequest();
        request.PhoneNumber = phone;

        var results = Validate(request);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(request.PhoneNumber)));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Hi")]
    public void InvalidMessage_ShouldFailValidation(string message)
    {
        var request = CreateValidRequest();
        request.Message = message;

        var results = Validate(request);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(request.Message)));
    }

    [Fact]
    public void LongName_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Name = new string('a', 101);

        var results = Validate(request);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(request.Name)));
    }

    [Fact]
    public void LongMessage_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Message = new string('a', 3001);

        var results = Validate(request);

        Assert.Contains(results,
            r => r.MemberNames.Contains(nameof(request.Message)));
    }
}