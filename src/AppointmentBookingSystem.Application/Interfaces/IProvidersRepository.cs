using AppointmentBookingSystem.Domain.Entities;

namespace AppointmentBookingSystem.Application.Interfaces;

public interface IProvidersRepository
{
    Task<int> CreateProviderAsync(Provider provider);

    Task<bool> ProviderExistsAsync(int providerId);
}