using AppointmentBookingSystem.DTOs.Request;
using AppointmentBookingSystem.DTOs.Response;

namespace AppointmentBookingSystem.Application.Services.Interfaces;

public interface ITimeSlotService
{
    Task<List<TimeSlotResponseDto>> GetAllTimeSlots();

    Task<int> CreateTimeSlotAsync(CreateTimeSlotDto createTimeSlotDto);
}