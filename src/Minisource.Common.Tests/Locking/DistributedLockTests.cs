using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Minisource.Common.Locking;
using Moq;
using Xunit;

namespace Minisource.Common.Tests.Locking;

public class DistributedLockTests
{
    private readonly Mock<ILogger<DistributedLockManager>> _loggerMock;
    private readonly IMemoryCache _memoryCache;

    public DistributedLockTests()
    {
        _loggerMock = new Mock<ILogger<DistributedLockManager>>();
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
    }

    [Fact]
    public async Task AcquireLock_ShouldReturnTrue_WhenLockIsAvailable()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "test-lock-" + Guid.NewGuid();

        // Act
        var result = await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task AcquireLock_ShouldReturnFalse_WhenLockIsAlreadyHeld()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "test-lock-" + Guid.NewGuid();

        // First acquisition
        await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Act - Second acquisition attempt
        var result = await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task ReleaseLock_ShouldAllowReacquisition()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "test-lock-" + Guid.NewGuid();

        // First acquisition
        await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Release
        await lockManager.ReleaseLockAsync(lockKey);

        // Act - Reacquisition
        var result = await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task LockScope_ShouldAutoRelease_WhenDisposed()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "test-lock-" + Guid.NewGuid();

        // Act
        using (var lockScope = await lockManager.AcquireLockScopeAsync(lockKey, TimeSpan.FromSeconds(30)))
        {
            lockScope.Should().NotBeNull();
        }

        // Lock should be released after dispose
        var result = await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task AcquireLock_WithTimeout_ShouldWaitForLockRelease()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "test-lock-" + Guid.NewGuid();

        // First acquisition with short expiry
        await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromMilliseconds(100));

        // Wait for expiry
        await Task.Delay(150);

        // Act - Second acquisition
        var result = await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ExtendLock_ShouldExtendExpiration()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "test-lock-" + Guid.NewGuid();

        await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(1));

        // Act
        var extended = await lockManager.ExtendLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Assert
        extended.Should().BeTrue();
    }

    [Fact]
    public async Task IsLockHeld_ShouldReturnTrue_WhenLockExists()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "test-lock-" + Guid.NewGuid();

        await lockManager.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30));

        // Act
        var isHeld = await lockManager.IsLockHeldAsync(lockKey);

        // Assert
        isHeld.Should().BeTrue();
    }

    [Fact]
    public async Task IsLockHeld_ShouldReturnFalse_WhenLockDoesNotExist()
    {
        // Arrange
        var lockManager = new DistributedLockManager(_memoryCache, _loggerMock.Object);
        var lockKey = "non-existent-lock";

        // Act
        var isHeld = await lockManager.IsLockHeldAsync(lockKey);

        // Assert
        isHeld.Should().BeFalse();
    }
}
