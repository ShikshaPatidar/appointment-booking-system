using AppointmentBookingSystem.Domain.Entities;

namespace AppointmentBookingSystem.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<bool> IsSlotBookedAsync(int slotId);

    Task<bool> HasOverlapAppointmentAsync(int slotId, int userId);
    Task AddAsync(Appointment appointment);

    Task CancelAppointmentAsync(int appointmentId);

}