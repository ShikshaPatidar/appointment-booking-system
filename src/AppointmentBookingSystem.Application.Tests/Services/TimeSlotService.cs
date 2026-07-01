using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Models;
using AppointmentBookingSystem.Application.Services;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.DTOs.Request;
using Moq;

namespace AppointmentBookingSystem.Application.Tests.Services;

public class TimeSlotServiceTests
{
    private readonly Mock<ITimeSlotsRepository> _timeSlotsRepositoryMock;
    private readonly TimeSlotService _systemUnderTest;

    public TimeSlotServiceTests()
    {
        _timeSlotsRepositoryMock = new Mock<ITimeSlotsRepository>();
        _systemUnderTest = new TimeSlotService(_timeSlotsRepositoryMock.Object);
    }

    [Fact]
    public async Task GetAllTimeSlots_ReturnsMappedResponseDtos()
    {
        // Arrange
        var timeSlots = new List<TimeSlot>
        {
            new TimeSlot
            {
                TimeSlotId = 1,
                StartTime = DateTime.UtcNow.AddHours(1),
                EndTime = DateTime.UtcNow.AddHours(2),
                IsBooked = false
            }
        };

        _timeSlotsRepositoryMock
            .Setup(r => r.GetAllTimeSlots())
            .ReturnsAsync(timeSlots);

        // Act
        var result = await _systemUnderTest.GetAllTimeSlots();

        // Assert
        Assert.Single(result);

        var dto = result.First();
        Assert.Equal(1, dto.Id);
        Assert.False(dto.IsBooked);
        Assert.Equal(timeSlots[0].StartTime, dto.StartTime);
        Assert.Equal(timeSlots[0].EndTime, dto.EndTime);
    }

    [Fact]
    public async Task CreateTimeSlotAsync_WhenEndTimeBeforeStartTime_ThrowsException()
    {
        var dto = new CreateTimeSlotDto
        {
            ProviderId = 1,
            StartTime = DateTime.UtcNow.AddHours(2),
            EndTime = DateTime.UtcNow.AddHours(1)
        };

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _systemUnderTest.CreateTimeSlotAsync(dto));
    }

    [Fact]
    public async Task CreateTimeSlotAsync_WhenStartTimeInPast_ThrowsException()
    {
        var dto = new CreateTimeSlotDto
        {
            ProviderId = 1,
            StartTime = DateTime.UtcNow.AddMinutes(-10),
            EndTime = DateTime.UtcNow.AddHours(1)
        };

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _systemUnderTest.CreateTimeSlotAsync(dto));
    }

    [Fact]
    public async Task CreateTimeSlotAsync_WhenProviderDoesNotExist_ThrowsException()
    {
        var dto = new CreateTimeSlotDto
        {
            ProviderId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2)
        };

        _timeSlotsRepositoryMock
            .Setup(r => r.ValidateTimeSlotAsync(dto.ProviderId, dto.StartTime, dto.EndTime))
            .ReturnsAsync(new TimeSlotValidationResult
            {
                ProviderExists = false,
                HasOverlap = false
            });

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _systemUnderTest.CreateTimeSlotAsync(dto));
    }

    [Fact]
    public async Task CreateTimeSlotAsync_WhenOverlappingSlotExists_ThrowsException()
    {
        var dto = new CreateTimeSlotDto
        {
            ProviderId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2)
        };

        _timeSlotsRepositoryMock
            .Setup(r => r.ValidateTimeSlotAsync(dto.ProviderId, dto.StartTime, dto.EndTime))
            .ReturnsAsync(new TimeSlotValidationResult
            {
                ProviderExists = true,
                HasOverlap = true
            });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _systemUnderTest.CreateTimeSlotAsync(dto));
    }

    [Fact]
    public async Task CreateTimeSlotAsync_WhenValid_CreatesTimeSlotAndReturnsId()
    {
        var dto = new CreateTimeSlotDto
        {
            ProviderId = 1,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2)
        };

        _timeSlotsRepositoryMock
            .Setup(r => r.ValidateTimeSlotAsync(dto.ProviderId, dto.StartTime, dto.EndTime))
            .ReturnsAsync(new TimeSlotValidationResult
            {
                ProviderExists = true,
                HasOverlap = false
            });

        _timeSlotsRepositoryMock
            .Setup(r => r.CreateTimeSlotAsync(It.IsAny<TimeSlot>()))
            .ReturnsAsync(10);

        // Act
        var result = await _systemUnderTest.CreateTimeSlotAsync(dto);

        // Assert
        Assert.Equal(10, result);

        _timeSlotsRepositoryMock.Verify(r =>
            r.CreateTimeSlotAsync(It.Is<TimeSlot>(ts =>
                ts.ProviderId == dto.ProviderId &&
                ts.StartTime == dto.StartTime &&
                ts.EndTime == dto.EndTime &&
                ts.IsBooked == false)),
            Times.Once);
    }
}
