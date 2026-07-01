using AppointmentBookingSystem.Application.Models;
using AppointmentBookingSystem.Domain.Entities;

namespace AppointmentBookingSystem.Application.Interfaces;

public interface ITimeSlotsRepository
{
    Task<List<TimeSlot>> GetAllTimeSlots();

    Task<TimeSlotValidationResult> ValidateTimeSlotAsync(
        int providerId,
        DateTime startTime,
        DateTime endTime);

    Task<int> CreateTimeSlotAsync(TimeSlot timeSlot);
}