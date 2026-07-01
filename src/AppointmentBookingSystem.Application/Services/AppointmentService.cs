using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services.Interfaces;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.DTOs.Request;
using Microsoft.Extensions.Logging;

namespace AppointmentBookingSystem.Application.Services;

public class AppointmentService(IAppointmentRepository appointmentRepository, ILogger<AppointmentService> logger): IAppointmentService
{
    public async Task<int> BookAppointmentAsync(CreateAppointmentDto dto, int userId)
    {

        var alreadyBooked = await appointmentRepository.IsSlotBookedAsync(dto.TimeSlotId);

        if (alreadyBooked)
            throw new InvalidOperationException("Appointment already booked");

        // Prevent overlapping appointments for the user
        var overlapAppointment = await appointmentRepository.HasOverlapAppointmentAsync(dto.TimeSlotId, userId);

        if (overlapAppointment)
            throw new InvalidOperationException("Appointment overlap");

        // Create appointment
        var appointment = new Appointment
        {
            UserId = userId,
            TimeSlotId = dto.TimeSlotId
        };

        await appointmentRepository.AddAsync(appointment);

        logger.LogInformation(
            "Appointment {AppointmentId} booked for User {UserId}",
            appointment.AppointmentId,
            userId);
        return appointment.AppointmentId;
    }

    public async Task CancelAppointmentAsync(int appointmentId)
    {
        // TODO: handle case of appointment not found
        await appointmentRepository.CancelAppointmentAsync(appointmentId);

        logger.LogInformation(
            "Appointment {AppointmentId} is cancelled.",
            appointmentId);
    }
}