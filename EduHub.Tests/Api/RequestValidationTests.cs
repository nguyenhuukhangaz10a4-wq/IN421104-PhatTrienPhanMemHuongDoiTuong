using System.ComponentModel.DataAnnotations;
using EduHub.API.Contracts;

namespace EduHub.Tests.Api;

public class RequestValidationTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void CreateEventRequest_InvalidFields_FailsValidation()
    {
        var req = new CreateEventRequest
        {
            Name = "",
            ClubId = Guid.NewGuid(),
            StartTime = DateTime.UtcNow.AddDays(-1),
            Capacity = 0
        };

        var errors = Validate(req);

        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreateEventRequest.Name)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreateEventRequest.StartTime)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreateEventRequest.Capacity)));
    }

    [Fact]
    public void CreateEventRequest_ValidFields_PassesValidation()
    {
        var req = new CreateEventRequest
        {
            Name = "Workshop .NET 10",
            ClubId = Guid.NewGuid(),
            StartTime = DateTime.UtcNow.AddDays(5),
            Capacity = 50
        };

        Assert.Empty(Validate(req));
    }

    [Fact]
    public void UpdateEventRequest_InvalidFields_FailsValidation()
    {
        var req = new UpdateEventRequest
        {
            Name = "",
            StartTime = DateTime.UtcNow.AddHours(-2),
            Capacity = -5
        };

        var errors = Validate(req);

        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(UpdateEventRequest.Name)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(UpdateEventRequest.StartTime)));
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(UpdateEventRequest.Capacity)));
    }
}
