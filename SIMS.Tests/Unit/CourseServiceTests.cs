using Moq;
using SIMS.Core.Entities;
using SIMS.Core.Interfaces;
using SIMS.Core.Models;
using SIMS.Services;
using Xunit;

namespace SIMS.Tests.Unit;

public class CourseServiceTests
{
    private readonly Mock<ICourseRepository> _courseRepo = new();
    private readonly Mock<IStudentRepository> _studentRepo = new();
    private readonly Mock<IEnrollmentRepository> _enrollmentRepo = new();
    private readonly CourseService _sut;

    public CourseServiceTests()
    {
        _sut = new CourseService(_courseRepo.Object, _studentRepo.Object, _enrollmentRepo.Object);
    }

    [Fact]
    public async Task AssignStudent_ValidCourse_EnrollsSuccessfully()
    {
        _studentRepo.Setup(r => r.GetByIdAsync("STU-001"))
            .ReturnsAsync(new StudentEntity { StudentId = "STU-001", FullName = "Pham The An" });
        _courseRepo.Setup(r => r.GetByCodeAsync("CS101"))
            .ReturnsAsync(new Course("CS101", "APDP", 4, 40));
        _enrollmentRepo.Setup(r => r.IsEnrolledAsync("STU-001", "CS101")).ReturnsAsync(false);
        _enrollmentRepo.Setup(r => r.GetEnrollmentCountAsync("CS101")).ReturnsAsync(10);

        var result = await _sut.AssignStudentToCourseAsync("STU-001", "CS101");

        Assert.True(result.IsSuccess);
        _enrollmentRepo.Verify(r => r.AddAsync(It.IsAny<Enrollment>()), Times.Once);
    }

    [Fact]
    public async Task AssignStudent_CourseAtMaxCapacity_ReturnsError()
    {
        _studentRepo.Setup(r => r.GetByIdAsync("STU-001"))
            .ReturnsAsync(new StudentEntity { StudentId = "STU-001", FullName = "Pham The An" });
        _courseRepo.Setup(r => r.GetByCodeAsync("CS101"))
            .ReturnsAsync(new Course("CS101", "APDP", 4, 30));
        _enrollmentRepo.Setup(r => r.IsEnrolledAsync("STU-001", "CS101")).ReturnsAsync(false);
        _enrollmentRepo.Setup(r => r.GetEnrollmentCountAsync("CS101")).ReturnsAsync(30);

        var result = await _sut.AssignStudentToCourseAsync("STU-001", "CS101");

        Assert.False(result.IsSuccess);
        Assert.Contains("is full", result.Message);
    }

    [Fact]
    public async Task AssignStudent_DuplicateEnrollment_Prevented()
    {
        _studentRepo.Setup(r => r.GetByIdAsync("STU-001"))
            .ReturnsAsync(new StudentEntity { StudentId = "STU-001", FullName = "Pham The An" });
        _courseRepo.Setup(r => r.GetByCodeAsync("CS101"))
            .ReturnsAsync(new Course("CS101", "APDP", 4, 40));
        _enrollmentRepo.Setup(r => r.IsEnrolledAsync("STU-001", "CS101")).ReturnsAsync(true);

        var result = await _sut.AssignStudentToCourseAsync("STU-001", "CS101");

        Assert.False(result.IsSuccess);
        Assert.Contains("already enrolled", result.Message);
    }
}
