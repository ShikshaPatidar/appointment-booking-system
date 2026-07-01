using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.DTOs.Request;
using AppointmentBookingSystem.DTOs.Response;

namespace AppointmentBookingSystem.Application.Services;

public class TimeSlotService(ITimeSlotsRepository timeSlotsRepository) : ITimeSlotService
{
    public async Task<List<TimeSlotResponseDto>> GetAllTimeSlots()
    {
        var timeslots = await timeSlotsRepository.GetAllTimeSlots();
        var timeSlotsList = timeslots.Select(x => new TimeSlotResponseDto
        {
            EndTime = x.EndTime,
            StartTime = x.StartTime,
            Id = x.TimeSlotId,
            IsBooked = x.IsBooked 
        }).ToList();
        
        return timeSlotsList;
    }

    public async Task<int> CreateTimeSlotAsync(CreateTimeSlotDto createTimeSlotDto)
    {
        // End must be after start
        if (createTimeSlotDto.EndTime <= createTimeSlotDto.StartTime)
        {
            throw new ArgumentException("End date must be after start date.");
        }

        // Cannot create slots in the past
        if (createTimeSlotDto.StartTime <= DateTime.UtcNow)
        {
            throw new ArgumentException("Cannot create a time slot in the past.");
        }

        var validationResult = await timeSlotsRepository.ValidateTimeSlotAsync(createTimeSlotDto.ProviderId,
            createTimeSlotDto.StartTime, createTimeSlotDto.EndTime);

        if (!validationResult.ProviderExists)
        {
            throw new KeyNotFoundException("Provider does not exist.");
        }

        if (validationResult.HasOverlap)
        {
            throw new InvalidOperationException("Provider already has a slot during this time.");
        }

        var timeSlot = new TimeSlot
        {
            StartTime = createTimeSlotDto.StartTime,
            EndTime = createTimeSlotDto.EndTime,
            ProviderId = createTimeSlotDto.ProviderId,
            IsBooked = false // Slot starts unbooked
        };

        return await timeSlotsRepository.CreateTimeSlotAsync(timeSlot);
    }
}