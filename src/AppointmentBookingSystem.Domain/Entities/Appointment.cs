namespace AppointmentBookingSystem.Domain.Entities;

public class Appointment
{
    public int AppointmentId { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null;

    public int TimeSlotId { get; set; }

    public TimeSlot TimeSlot { get; set; } = null;

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

}