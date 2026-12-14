using System.Security.Claims;
using SIMS.Core.Entities;
using SIMS.Core.Models;

namespace SIMS.Core.Interfaces;

public interface IStudentService
{
    Task<OperationResult> RegisterStudentAsync(StudentEntity student);
    Task<PagedResult<StudentEntity>> GetStudentsAsync(int page, int pageSize, string? search);
    Task<StudentEntity?> GetStudentByIdAsync(string studentId);
}

public interface ICourseService
{
    Task<IReadOnlyList<Course>> GetAllCoursesAsync();
    Task<OperationResult> CreateCourseAsync(Course course);
    Task<OperationResult> AssignStudentToCourseAsync(string studentId, string courseCode);
}

public interface IAuthService
{
    Task<ClaimsPrincipal?> AuthenticateAsync(string email, string password);
}

public interface IPasswordHasher
{
    string HashPassword(string plainTextPassword);
    bool VerifyPassword(string plainTextPassword, string passwordHash);
}
