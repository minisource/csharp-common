using FluentAssertions;
using Minisource.Common.Exceptions;
using Xunit;

namespace Minisource.Common.Tests.Exceptions;

public class ServiceExceptionTests
{
    [Fact]
    public void ServiceException_ShouldCreateWithMessage()
    {
        // Arrange & Act
        var exception = new ServiceException("Something went wrong");

        // Assert
        exception.Message.Should().Be("Something went wrong");
        exception.ErrorCode.Should().BeNull();
    }

    [Fact]
    public void ServiceException_ShouldCreateWithMessageAndErrorCode()
    {
        // Arrange & Act
        var exception = new ServiceException("Something went wrong", "ERR001");

        // Assert
        exception.Message.Should().Be("Something went wrong");
        exception.ErrorCode.Should().Be("ERR001");
    }

    [Fact]
    public void ServiceException_ShouldCreateWithInnerException()
    {
        // Arrange
        var innerException = new InvalidOperationException("Inner error");

        // Act
        var exception = new ServiceException("Something went wrong", innerException);

        // Assert
        exception.Message.Should().Be("Something went wrong");
        exception.InnerException.Should().Be(innerException);
    }

    [Fact]
    public void NotFoundException_ShouldCreateWithResourceName()
    {
        // Arrange & Act
        var exception = new NotFoundException("User", "123");

        // Assert
        exception.Message.Should().Contain("User");
        exception.Message.Should().Contain("123");
        exception.ResourceType.Should().Be("User");
        exception.ResourceId.Should().Be("123");
    }

    [Fact]
    public void NotFoundException_ShouldCreateWithMessage()
    {
        // Arrange & Act
        var exception = new NotFoundException("Resource not found");

        // Assert
        exception.Message.Should().Be("Resource not found");
    }

    [Fact]
    public void ValidationException_ShouldCreateWithErrors()
    {
        // Arrange
        var errors = new Dictionary<string, string[]>
        {
            { "Email", new[] { "Email is required" } }
        };

        // Act
        var exception = new ValidationException(errors);

        // Assert
        exception.Errors.Should().BeEquivalentTo(errors);
    }

    [Fact]
    public void ValidationException_ShouldCreateWithSingleError()
    {
        // Arrange & Act
        var exception = new ValidationException("Email", "Email is required");

        // Assert
        exception.Errors.Should().ContainKey("Email");
        exception.Errors["Email"].Should().Contain("Email is required");
    }

    [Fact]
    public void UnauthorizedException_ShouldCreateWithMessage()
    {
        // Arrange & Act
        var exception = new UnauthorizedException("Invalid token");

        // Assert
        exception.Message.Should().Be("Invalid token");
    }

    [Fact]
    public void UnauthorizedException_ShouldCreateWithDefaultMessage()
    {
        // Arrange & Act
        var exception = new UnauthorizedException();

        // Assert
        exception.Message.Should().NotBeEmpty();
    }

    [Fact]
    public void ForbiddenException_ShouldCreateWithMessage()
    {
        // Arrange & Act
        var exception = new ForbiddenException("Access denied to resource");

        // Assert
        exception.Message.Should().Be("Access denied to resource");
    }

    [Fact]
    public void ForbiddenException_ShouldCreateWithResourceInfo()
    {
        // Arrange & Act
        var exception = new ForbiddenException("Admin", "delete");

        // Assert
        exception.Message.Should().Contain("Admin");
        exception.Message.Should().Contain("delete");
    }

    [Fact]
    public void ConflictException_ShouldCreateWithMessage()
    {
        // Arrange & Act
        var exception = new ConflictException("Resource already exists");

        // Assert
        exception.Message.Should().Be("Resource already exists");
    }

    [Fact]
    public void RateLimitException_ShouldCreateWithRetryAfter()
    {
        // Arrange & Act
        var exception = new RateLimitException(60);

        // Assert
        exception.RetryAfterSeconds.Should().Be(60);
    }
}
