using System.Security.Cryptography;
using System.Text;
using AppointmentBookingSystem.Application.Interfaces;
using AppointmentBookingSystem.Application.Services;
using AppointmentBookingSystem.Domain.Entities;
using AppointmentBookingSystem.DTOs.Request;
using Moq;

namespace AppointmentBookingSystem.Application.Tests.Services;


public class AuthServiceTests
{
    private readonly Mock<IAuthRepository> _authRepositoryMock;
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock;
    private readonly AuthService _systemUnderTest;

    public AuthServiceTests()
    {
        _authRepositoryMock = new Mock<IAuthRepository>();
        _jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();
        _systemUnderTest = new AuthService(
            _authRepositoryMock.Object,
            _jwtTokenGeneratorMock.Object);
    }

    // -------------------- RegisterAsync --------------------

    [Fact]
    public async Task RegisterAsync_WhenUserAlreadyExists_ThrowsException()
    {
        var dto = new RegistrationDto
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        _authRepositoryMock
            .Setup(r => r.IsUserAlreadyExist(dto.Email))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _systemUnderTest.RegisterAsync(dto));

        _authRepositoryMock.Verify(
            r => r.CreateUserAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenNewUser_CreatesUser()
    {
        var dto = new RegistrationDto
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        _authRepositoryMock
            .Setup(r => r.IsUserAlreadyExist(dto.Email))
            .ReturnsAsync(false);

        await _systemUnderTest.RegisterAsync(dto);

        _authRepositoryMock.Verify(r =>
            r.CreateUserAsync(It.Is<User>(u =>
                u.Email == dto.Email &&
                u.PasswordHash.Length > 0 &&
                u.PasswordSalt.Length > 0)),
            Times.Once);
    }

    // -------------------- LoginAsync --------------------

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ThrowsException()
    {
        var dto = new LoginDto
        {
            EmailId = "test@test.com",
            Password = "Password123!"
        };

        _authRepositoryMock
            .Setup(r => r.GetUserDetails(dto.EmailId))
            .ReturnsAsync((User)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _systemUnderTest.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordIsInvalid_ThrowsUnauthorized()
    {
        var dto = new LoginDto
        {
            EmailId = "test@test.com",
            Password = "WrongPassword"
        };

        using var hmac = new HMACSHA256();
        var user = new User
        {
            Email = dto.EmailId,
            PasswordSalt = hmac.Key,
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("CorrectPassword"))
        };

        _authRepositoryMock
            .Setup(r => r.GetUserDetails(dto.EmailId))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _systemUnderTest.LoginAsync(dto));

        _jwtTokenGeneratorMock.Verify(
            j => j.GenerateToken(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenCredentialsAreValid_ReturnsJwtToken()
    {
        var dto = new LoginDto
        {
            EmailId = "test@test.com",
            Password = "Password123!"
        };

        using var hmac = new HMACSHA256();
        var user = new User
        {
            Email = dto.EmailId,
            PasswordSalt = hmac.Key,
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password))
        };

        _authRepositoryMock
            .Setup(r => r.GetUserDetails(dto.EmailId))
            .ReturnsAsync(user);

        _jwtTokenGeneratorMock
            .Setup(j => j.GenerateToken(user))
            .Returns("fake-jwt-token");

        var result = await _systemUnderTest.LoginAsync(dto);

        Assert.Equal("fake-jwt-token", result);

        _jwtTokenGeneratorMock.Verify(
            j => j.GenerateToken(user),
            Times.Once);
    }
}
