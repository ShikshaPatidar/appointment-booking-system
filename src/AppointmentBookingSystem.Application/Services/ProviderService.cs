using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.Domain.Entities;

namespace AppointmentBookingSystem.Application.Services;

public class ProviderService(IProvidersRepository providersRepository) : IProviderService
{
    public async Task<int> CreateProviderAsync(string name)
    {

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Provider name is required.");

        var provider = new Provider()
        {
            Name = name,
        };

        return await providersRepository.CreateProviderAsync(provider);
    }

    public async Task<bool> ProviderExistsAsync(int providerId)
    {
       return await providersRepository.ProviderExistsAsync(providerId);
    }
}