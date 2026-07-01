using System.Security.Cryptography;
using System.Text;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.Infrastructure.Data;
using AppointmentBookingSystem.API.Startup;
using AppointmentBookingSystem.API.Startup.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.ConfigureServices();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        $"Data Source={Path.Combine(AppContext.BaseDirectory, "AppointmentBookingSystem.db")}"));



var config = builder.Configuration;


builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = config["JWTSettings:Issuer"],

            ValidateAudience = true,
            ValidAudience = config["JWTSettings:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["JWTSettings:Key"]!))
        };
    });

builder.Services.AddAuthorization();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var adminEmail = "admin@test.com";

    var admin = context.Users.SingleOrDefault(u => u.Email == adminEmail);

    if (admin == null)
    {
        using var hmac = new HMACSHA256();

        admin = new User
        {
            Email = adminEmail,
            PasswordSalt = hmac.Key,
            PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes("Admin@123")),
            Role = "Admin"
        };

        context.Users.Add(admin);
        context.SaveChanges();
    }
    else if (admin.Role != "Admin")
    {
        admin.Role = "Admin";
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();

app.Run();