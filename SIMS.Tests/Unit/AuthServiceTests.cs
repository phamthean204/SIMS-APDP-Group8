using System.Security.Claims;
using Moq;
using SIMS.Core.Interfaces;
using SIMS.Core.Models;
using SIMS.Services;
using Xunit;

namespace SIMS.Tests.Unit;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_userRepo.Object, _hasher.Object);
    }

    [Fact]
    public async Task AuthenticateAsync_ValidCredentials_ReturnsClaimsPrincipal()
    {
        var user = new UserAccountRecord("ADM-001", "Admin", "admin@uni.edu.vn", "HASHED", "Admin");
        _userRepo.Setup(r => r.GetByEmailAsync("admin@uni.edu.vn")).ReturnsAsync(user);
        _hasher.Setup(h => h.VerifyPassword("Admin@123", "HASHED")).Returns(true);

        var principal = await _sut.AuthenticateAsync("admin@uni.edu.vn", "Admin@123");

        Assert.NotNull(principal);
        Assert.Equal("Admin", principal!.FindFirst(ClaimTypes.Role)?.Value);
    }

    [Fact]
    public async Task AuthenticateAsync_InvalidPassword_ReturnsNull()
    {
        var user = new UserAccountRecord("ADM-001", "Admin", "admin@uni.edu.vn", "HASHED", "Admin");
        _userRepo.Setup(r => r.GetByEmailAsync("admin@uni.edu.vn")).ReturnsAsync(user);
        _hasher.Setup(h => h.VerifyPassword("WrongPass", "HASHED")).Returns(false);

        var principal = await _sut.AuthenticateAsync("admin@uni.edu.vn", "WrongPass");

        Assert.Null(principal);
    }
}
