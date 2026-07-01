using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.DTOs.Request;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppointmentBookingSystem.Application.Tests.Services;

public class AppointmentServiceTests
{
    private readonly AppointmentService _systemUnderTest;
    private readonly Mock<IAppointmentRepository> _mockAppointmentRepository = new();
    private readonly Mock<ILogger<AppointmentService>> _mockAppointmentServiceLogger = new();

    public AppointmentServiceTests()
    {
        _systemUnderTest =
            new AppointmentService(_mockAppointmentRepository.Object, _mockAppointmentServiceLogger.Object);
    }


    [Fact]
    public async Task BookAppointmentAsync_WhenSlotAlreadyBooked_ThrowsException()
    {
        // Arrange
        var dto = new CreateAppointmentDto
        {
            TimeSlotId = 1
        };

        var userId = 100;

        _mockAppointmentRepository
            .Setup(r => r.IsSlotBookedAsync(dto.TimeSlotId))
            .ReturnsAsync(true);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _systemUnderTest.BookAppointmentAsync(dto, userId));

        // Assert
        Assert.Equal("Appointment already booked", exception.Message);

        _mockAppointmentRepository.Verify(
            r => r.AddAsync(It.IsAny<Appointment>()),
            Times.Never);
    }

    [Fact]
    public async Task BookAppointmentAsync_WhenOverlappingAppointment_ThrowsException()
    {
        // Arrange
        var dto = new CreateAppointmentDto
        {
            TimeSlotId = 1
        };

        var userId = 100;

        _mockAppointmentRepository
            .Setup(r => r.HasOverlapAppointmentAsync(dto.TimeSlotId, userId))
            .ReturnsAsync(true);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _systemUnderTest.BookAppointmentAsync(dto, userId));

        // Assert
        Assert.Equal("Appointment overlap", exception.Message);

        _mockAppointmentRepository.Verify(
            r => r.AddAsync(It.IsAny<Appointment>()),
            Times.Never);
    }

    [Fact]
    public async Task BookAppointmentAsync_WhenNoOverlappingAppointment_SuccessfulBooking()
    {
        var dto = new CreateAppointmentDto
        {
            TimeSlotId = 1
        };
        var userId = 100;
        _mockAppointmentRepository.Setup(x => x.IsSlotBookedAsync(dto.TimeSlotId)).ReturnsAsync(false);
        _mockAppointmentRepository.Setup(x => x.HasOverlapAppointmentAsync(dto.TimeSlotId, userId)).ReturnsAsync(false);
        _mockAppointmentRepository.Setup(x => x.AddAsync(It.IsAny<Appointment>())).Returns(Task.CompletedTask);


        await _systemUnderTest.BookAppointmentAsync(dto, userId);
        _mockAppointmentRepository.Verify(
            r => r.AddAsync(It.IsAny<Appointment>()),
            Times.Once);

    }

    [Fact]
    public async Task CancelAppointmentAsync_CallsRepository()
    {
        var appointmentId = 1;

        await _systemUnderTest.CancelAppointmentAsync(appointmentId);

        _mockAppointmentRepository.Verify(
            r => r.CancelAppointmentAsync(appointmentId),
            Times.Once);
    }
}