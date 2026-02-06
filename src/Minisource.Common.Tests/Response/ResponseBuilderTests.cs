using FluentAssertions;
using Minisource.Common.Response;
using Xunit;

namespace Minisource.Common.Tests.Response;

public class ResponseBuilderTests
{
    [Fact]
    public void Success_ShouldReturnSuccessResponse()
    {
        // Arrange & Act
        var response = ResponseBuilder.Success("Operation successful");

        // Assert
        response.Success.Should().BeTrue();
        response.Message.Should().Be("Operation successful");
        response.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Success_WithData_ShouldReturnSuccessResponseWithData()
    {
        // Arrange
        var data = new { Id = 1, Name = "Test" };

        // Act
        var response = ResponseBuilder.Success(data, "Data retrieved");

        // Assert
        response.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(data);
        response.Message.Should().Be("Data retrieved");
    }

    [Fact]
    public void Error_ShouldReturnErrorResponse()
    {
        // Arrange & Act
        var response = ResponseBuilder.Error("Something went wrong");

        // Assert
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Something went wrong");
    }

    [Fact]
    public void Error_WithErrors_ShouldReturnErrorResponseWithErrors()
    {
        // Arrange
        var errors = new List<string> { "Error 1", "Error 2" };

        // Act
        var response = ResponseBuilder.Error("Validation failed", errors);

        // Assert
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Validation failed");
        response.Errors.Should().BeEquivalentTo(errors);
    }

    [Fact]
    public void Created_ShouldReturnCreatedResponse()
    {
        // Arrange
        var data = new { Id = 1 };

        // Act
        var response = ResponseBuilder.Created(data, "Resource created");

        // Assert
        response.Success.Should().BeTrue();
        response.Data.Should().BeEquivalentTo(data);
        response.Message.Should().Be("Resource created");
    }

    [Fact]
    public void NotFound_ShouldReturnNotFoundResponse()
    {
        // Arrange & Act
        var response = ResponseBuilder.NotFound("Resource not found");

        // Assert
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Resource not found");
    }

    [Fact]
    public void ValidationError_ShouldReturnValidationErrorResponse()
    {
        // Arrange
        var validationErrors = new Dictionary<string, string[]>
        {
            { "Email", new[] { "Email is required", "Email format is invalid" } },
            { "Password", new[] { "Password is too short" } }
        };

        // Act
        var response = ResponseBuilder.ValidationError(validationErrors);

        // Assert
        response.Success.Should().BeFalse();
        response.ValidationErrors.Should().BeEquivalentTo(validationErrors);
    }

    [Fact]
    public void Unauthorized_ShouldReturnUnauthorizedResponse()
    {
        // Arrange & Act
        var response = ResponseBuilder.Unauthorized("Invalid credentials");

        // Assert
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Invalid credentials");
    }

    [Fact]
    public void Forbidden_ShouldReturnForbiddenResponse()
    {
        // Arrange & Act
        var response = ResponseBuilder.Forbidden("Access denied");

        // Assert
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Access denied");
    }
}
