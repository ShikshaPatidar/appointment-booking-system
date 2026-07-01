using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.Infrastructure.Repositories;
using AppointmentBookingSystem.Infrastructure.Tests.Data;

namespace AppointmentBookingSystem.Infrastructure.Tests.Repositories;


public class AppointmentRepositoryTests
{
    [Fact]
    public async Task IsSlotBookedAsync_WhenSlotIsBooked_ReturnsTrue()
    {
        using var context = DbContextFactory.Create();
        var repository = new AppointmentRepository(context);

        context.TimeSlots.Add(new TimeSlot
        {
            TimeSlotId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2),
            IsBooked = true
        });
        await context.SaveChangesAsync();

        var result = await repository.IsSlotBookedAsync(1);

        Assert.True(result);
    }

    [Fact]
    public async Task IsSlotBookedAsync_WhenSlotNotBooked_ReturnsFalse()
    {
        using var context = DbContextFactory.Create();
        var repository = new AppointmentRepository(context);

        context.TimeSlots.Add(new TimeSlot
        {
            TimeSlotId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2),
            IsBooked = false
        });
        await context.SaveChangesAsync();

        var result = await repository.IsSlotBookedAsync(1);

        Assert.False(result);
    }

    [Fact]
    public async Task HasOverlapAppointmentAsync_WhenSlotDoesNotExist_ReturnsFalse()
    {
        using var context = DbContextFactory.Create();
        var repository = new AppointmentRepository(context);

        var result = await repository.HasOverlapAppointmentAsync(99, 1);

        Assert.False(result);
    }

    [Fact]
    public async Task HasOverlapAppointmentAsync_WhenOverlapExists_ReturnsTrue()
    {
        using var context = DbContextFactory.Create();
        var repository = new AppointmentRepository(context);

        var slot = new TimeSlot
        {
            TimeSlotId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2),
            IsBooked = true
        };

        context.TimeSlots.Add(slot);
        context.Appointments.Add(new Appointment
        {
            UserId = 10,
            TimeSlot = slot
        });
        await context.SaveChangesAsync();

        var result = await repository.HasOverlapAppointmentAsync(1, 10);

        Assert.True(result);
    }

    [Fact]
    public async Task AddAsync_CreatesAppointmentAndBooksSlot()
    {
        using var context = DbContextFactory.Create();
        var repository = new AppointmentRepository(context);

        context.TimeSlots.Add(new TimeSlot
        {
            TimeSlotId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2),
            IsBooked = false
        });
        await context.SaveChangesAsync();

        await repository.AddAsync(new Appointment
        {
            UserId = 5,
            TimeSlotId = 1
        });

        var slot = context.TimeSlots.Single();
        var appointment = context.Appointments.Single();

        Assert.True(slot.IsBooked);
        Assert.Equal(5, appointment.UserId);
    }
    
    [Fact]
    public async Task CancelAppointmentAsync_RemovesAppointmentAndUnbooksSlot()
    {
        using var context = DbContextFactory.Create();
        var repository = new AppointmentRepository(context);

        var slot = new TimeSlot
        {
            TimeSlotId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2),
            IsBooked = true
        };

        var appointment = new Appointment
        {
            UserId = 5,
            TimeSlot = slot
        };

        context.TimeSlots.Add(slot);
        context.Appointments.Add(appointment);
        await context.SaveChangesAsync();

        await repository.CancelAppointmentAsync(appointment.AppointmentId);

        Assert.False(context.TimeSlots.Single().IsBooked);
        Assert.Empty(context.Appointments);
    }
}
