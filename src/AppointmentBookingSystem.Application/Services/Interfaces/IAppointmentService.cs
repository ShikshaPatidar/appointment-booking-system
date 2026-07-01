using AppointmentBookingSystem.DTOs.Request;

namespace AppointmentBookingSystem.Application.Services.Interfaces;

public interface IAppointmentService
{
    Task<int> BookAppointmentAsync(CreateAppointmentDto dto, int userId);

    Task CancelAppointmentAsync(int appointmentId);
}