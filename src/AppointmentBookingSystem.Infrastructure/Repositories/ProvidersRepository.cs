using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Infrastructure.Repositories;

public class ProvidersRepository(AppDbContext appDbContext): IProvidersRepository
{
    public async Task<int> CreateProviderAsync(Provider  provider)
    {
        await appDbContext.Providers.AddAsync(provider);

        await appDbContext.SaveChangesAsync();
        return provider.ProviderId;
    }

    public async Task<bool> ProviderExistsAsync(int providerId)
    {
        return await appDbContext.Providers.AnyAsync(x => x.ProviderId ==  providerId);
    }
}