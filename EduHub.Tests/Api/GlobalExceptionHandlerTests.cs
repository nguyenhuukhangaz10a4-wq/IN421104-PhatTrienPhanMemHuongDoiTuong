using System.Text.Json;
using EduHub.API.Middleware;
using EduHub.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Api;

public class GlobalExceptionHandlerTests
{
    private static async Task<(int StatusCode, string? ContentType, ProblemDetails Problem)> InvokeAsync(
        Exception ex, string environmentName)
    {
        var env = new Mock<IHostEnvironment>();
        env.SetupGet(x => x.EnvironmentName).Returns(environmentName);

        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance, env.Object);
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Path = "/api/events/123/registrations";
        context.TraceIdentifier = "trace-test-001";
        context.Response.Body = new MemoryStream();

        var handled = await handler.TryHandleAsync(context, ex, CancellationToken.None);
        Assert.True(handled);

        context.Response.Body.Position = 0;
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(
            context.Response.Body,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.NotNull(problem);
        return (context.Response.StatusCode, context.Response.ContentType, problem!);
    }

    [Theory]
    [InlineData(typeof(NotFoundException), 404)]
    [InlineData(typeof(ConflictException), 409)]
    [InlineData(typeof(BusinessRuleException), 400)]
    public async Task TryHandleAsync_MapsAppExceptionsToExpectedStatus(Type exType, int expectedStatus)
    {
        var ex = (Exception)Activator.CreateInstance(exType, "Chi tiết lỗi")!;
        var (status, contentType, problem) = await InvokeAsync(ex, Environments.Production);

        Assert.Equal(expectedStatus, status);
        Assert.StartsWith("application/problem+json", contentType);
        Assert.Equal(expectedStatus, problem.Status);
        Assert.Equal("Chi tiết lỗi", problem.Detail);
        Assert.Equal("/api/events/123/registrations", problem.Instance);
        Assert.True(problem.Extensions.ContainsKey("traceId"));
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedError_HidesMessageInProduction_ShowsInDevelopment()
    {
        var secretError = new InvalidOperationException("DB password leaked");

        var (prodStatus, _, prodProblem) = await InvokeAsync(secretError, Environments.Production);
        Assert.Equal(500, prodStatus);
        Assert.DoesNotContain("DB password leaked", prodProblem.Detail);

        var (devStatus, _, devProblem) = await InvokeAsync(secretError, Environments.Development);
        Assert.Equal(500, devStatus);
        Assert.Equal("DB password leaked", devProblem.Detail);
    }
}
