using Moq;
using SIMS.Core.Interfaces;
using SIMS.Core.Models;
using SIMS.Services;
using SIMS.Services.Validators;
using Xunit;

namespace SIMS.Tests.Unit;

public class StudentServiceTests
{
    private readonly Mock<IStudentRepository> _repoMock = new();
    private readonly StudentService _sut;

    public StudentServiceTests()
    {
        _sut = new StudentService(_repoMock.Object, new StudentValidator());
    }

    [Fact]
    public async Task RegisterAsync_ValidStudent_ReturnsSuccess()
    {
        var student = new StudentEntity
        {
            StudentId = "STU-1001",
            FullName = "Nguyen Minh Anh",
            Email = "anh.nm@uni.edu.vn",
            Major = "Computer Science",
            Gpa = 3.82
        };
        _repoMock.Setup(r => r.GetByIdAsync("STU-1001")).ReturnsAsync((StudentEntity?)null);

        var result = await _sut.RegisterStudentAsync(student);

        Assert.True(result.IsSuccess);
        _repoMock.Verify(r => r.AddAsync(student), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateStudentId_ReturnsFailure()
    {
        var existing = new StudentEntity
        {
            StudentId = "STU-1001",
            FullName = "Existing Student",
            Email = "old@uni.edu.vn",
            Major = "IT",
            Gpa = 3.20
        };
        _repoMock.Setup(r => r.GetByIdAsync("STU-1001")).ReturnsAsync(existing);

        var result = await _sut.RegisterStudentAsync(existing);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<StudentEntity>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("@uni.edu.vn")]
    public async Task RegisterAsync_InvalidEmail_ValidationFails(string invalidEmail)
    {
        var student = new StudentEntity
        {
            StudentId = "STU-2002",
            FullName = "Test User",
            Email = invalidEmail,
            Major = "SE",
            Gpa = 3.10
        };

        var result = await _sut.RegisterStudentAsync(student);

        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid email", result.Message);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(4.05)]
    public async Task RegisterAsync_OutOfRangeGpa_ValidationFails(double invalidGpa)
    {
        var student = new StudentEntity
        {
            StudentId = "STU-2003",
            FullName = "Test User",
            Email = "valid@uni.edu.vn",
            Major = "SE",
            Gpa = invalidGpa
        };

        var result = await _sut.RegisterStudentAsync(student);

        Assert.False(result.IsSuccess);
        Assert.Contains("GPA", result.Message);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsCorrectPageMetadata()
    {
        var sample = new List<StudentEntity>
        {
            new() { StudentId = "STU-001", FullName = "Student 1", Email = "s1@uni.edu.vn", Major = "CS", Gpa = 3.5 }
        };
        _repoMock.Setup(r => r.GetPagedAsync(1, 10, null))
            .ReturnsAsync(new PagedResult<StudentEntity>(sample, 25, 1, 10));

        var page = await _sut.GetStudentsAsync(1, 10, null);

        Assert.Equal(3, page.TotalPages);
        Assert.Single(page.Items);
    }
}
