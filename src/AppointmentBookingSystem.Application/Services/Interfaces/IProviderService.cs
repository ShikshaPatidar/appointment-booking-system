namespace AppointmentBookingSystem.Application.Services.Interfaces;

public interface IProviderService
{
    Task<int> CreateProviderAsync(string name);
    Task<bool> ProviderExistsAsync(int providerId);
}