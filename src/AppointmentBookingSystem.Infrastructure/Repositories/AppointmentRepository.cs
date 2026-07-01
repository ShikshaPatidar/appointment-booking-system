using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Infrastructure.Repositories;

public class AppointmentRepository(AppDbContext dbContext) : IAppointmentRepository
{
    public async Task<bool> IsSlotBookedAsync(int slotId)
    {
        return await dbContext.TimeSlots
            .Where(s => s.TimeSlotId == slotId)
            .Select(s => s.IsBooked)
            .SingleOrDefaultAsync();
    }

    public async Task<bool> HasOverlapAppointmentAsync(int slotId, int userId)
    {
        var slot = await dbContext.TimeSlots
            .SingleOrDefaultAsync(s => s.TimeSlotId == slotId);

        if (slot == null)
            return false;

        return await dbContext.Appointments
            .Include(a => a.TimeSlot)
            .AnyAsync(a =>
                a.UserId == userId &&
                a.TimeSlot.StartTime < slot.EndTime &&
                a.TimeSlot.EndTime > slot.StartTime);
    }


    public async Task AddAsync(Appointment appointment)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();

        var slot = await dbContext.TimeSlots
            .SingleAsync(s => s.TimeSlotId == appointment.TimeSlotId);

        slot.IsBooked = true;

        dbContext.Appointments.Add(appointment);

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task CancelAppointmentAsync(int appointmentId)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();

        var appointment = await dbContext.Appointments.Include(x => x.TimeSlot)
            .FirstOrDefaultAsync(x => x.AppointmentId == appointmentId);

        if (appointment == null)
            return;

        appointment.TimeSlot.IsBooked = false;

        dbContext.Appointments.Remove(appointment);

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}