using AppointmentBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Infrastructure.Tests.Data;

public static class DbContextFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        var context = new AppDbContext(options);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();

        return context;
    }
}
