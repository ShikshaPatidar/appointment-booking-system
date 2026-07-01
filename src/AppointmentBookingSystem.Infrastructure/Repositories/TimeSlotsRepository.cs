using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Models;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Infrastructure.Repositories;

public class TimeSlotsRepository(AppDbContext appDbContext) : ITimeSlotsRepository
{
    public async Task<List<TimeSlot>> GetAllTimeSlots()
    {
        var timeSlotsList = await appDbContext.TimeSlots.
            AsNoTracking().
            ToListAsync();
        return timeSlotsList;
    }


    public async Task<TimeSlotValidationResult> ValidateTimeSlotAsync(
        int providerId,
        DateTime startTime,
        DateTime endTime)
    {
        var providerExists = await appDbContext.Providers
            .AnyAsync(p => p.ProviderId == providerId);

        var hasOverlap = await appDbContext.TimeSlots.AnyAsync(ts =>
            ts.ProviderId == providerId &&
            ts.StartTime < endTime &&
            ts.EndTime > startTime
        );

        return new TimeSlotValidationResult
        {
            ProviderExists = providerExists,
            HasOverlap = hasOverlap
        };
    }

    public async Task<int> CreateTimeSlotAsync(TimeSlot timeSlot)
    {

        appDbContext.TimeSlots.Add(timeSlot);
        await appDbContext.SaveChangesAsync();

       return timeSlot.ProviderId;
    }
}