namespace AppointmentBookingSystem.Domain.Entities;

public class Provider
{
    
    public int ProviderId { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<TimeSlot> TimeSlots { get; set; }
        = new List<TimeSlot>();

}