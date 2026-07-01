using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.Infrastructure.Repositories;
using AppointmentBookingSystem.Infrastructure.Tests.Data;

namespace AppointmentBookingSystem.Infrastructure.Tests.Repositories;


public class ProvidersRepositoryTests
{
    [Fact]
    public async Task CreateProviderAsync_PersistsProviderAndReturnsId()
    {
        // Arrange
        using var context = DbContextFactory.Create();
        var repository = new ProvidersRepository(context);

        var provider = new Provider
        {
            Name = "Test Provider"
        };

        // Act
        var id = await repository.CreateProviderAsync(provider);

        // Assert
        Assert.Equal(1, id);
        Assert.Single(context.Providers);

        var savedProvider = context.Providers.Single();
        Assert.Equal("Test Provider", savedProvider.Name);
    }

    [Fact]
    public async Task ProviderExistsAsync_WhenProviderExists_ReturnsTrue()
    {
        // Arrange
        using var context = DbContextFactory.Create();
        context.Providers.Add(new Provider { Name = "Existing Provider" });
        await context.SaveChangesAsync();

        var repository = new ProvidersRepository(context);

        // Act
        var exists = await repository.ProviderExistsAsync(1);

        // Assert
        Assert.True(exists);
    }

    [Fact]
    public async Task ProviderExistsAsync_WhenProviderDoesNotExist_ReturnsFalse()
    {
        // Arrange
        using var context = DbContextFactory.Create();
        var repository = new ProvidersRepository(context);

        // Act
        var exists = await repository.ProviderExistsAsync(99);

        // Assert
        Assert.False(exists);
    }
}
