using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services;
using AppointmentBookingSystem.Domain.Entities;
using Moq;

namespace AppointmentBookingSystem.Application.Tests.Services;


public class ProviderServiceTests
{
    private readonly Mock<IProvidersRepository> _providersRepositoryMock;
    private readonly ProviderService _systemUnderTest;

    public ProviderServiceTests()
    {
        _providersRepositoryMock = new Mock<IProvidersRepository>();
        _systemUnderTest = new ProviderService(_providersRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateProviderAsync_WhenNameIsNullOrWhitespace_ThrowsException()
    {
        // Arrange
        var invalidName = " ";

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            _systemUnderTest.CreateProviderAsync(invalidName));

        // Assert
        Assert.Equal("Provider name is required.", exception.Message);

        _providersRepositoryMock.Verify(
            r => r.CreateProviderAsync(It.IsAny<Provider>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProviderAsync_WhenValidName_CreatesProviderAndReturnsId()
    {
        // Arrange
        const string providerName = "Test Provider";

        _providersRepositoryMock
            .Setup(r => r.CreateProviderAsync(It.IsAny<Provider>()))
            .ReturnsAsync(1);

        // Act
        var result = await _systemUnderTest.CreateProviderAsync(providerName);

        // Assert
        Assert.Equal(1, result);

        _providersRepositoryMock.Verify(r =>
            r.CreateProviderAsync(It.Is<Provider>(p =>
                p.Name == providerName)),
            Times.Once);
    }

    [Fact]
    public async Task ProviderExistsAsync_WhenProviderExists_ReturnsTrue()
    {
        // Arrange
        const int providerId = 10;

        _providersRepositoryMock
            .Setup(r => r.ProviderExistsAsync(providerId))
            .ReturnsAsync(true);

        // Act
        var result = await _systemUnderTest.ProviderExistsAsync(providerId);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ProviderExistsAsync_WhenProviderDoesNotExist_ReturnsFalse()
    {
        // Arrange
        const int providerId = 20;

        _providersRepositoryMock
            .Setup(r => r.ProviderExistsAsync(providerId))
            .ReturnsAsync(false);

        // Act
        var result = await _systemUnderTest.ProviderExistsAsync(providerId);

        // Assert
        Assert.False(result);
    }
}
