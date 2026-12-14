using SIMS.Core.Entities;
using SIMS.Core.Models;

namespace SIMS.Core.Interfaces;

public interface IStudentRepository
{
    Task<StudentEntity?> GetByIdAsync(string studentId);
    Task<PagedResult<StudentEntity>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null);
    Task AddAsync(StudentEntity student);
    IAsyncEnumerable<StudentEntity> StreamAllAsync();
}

public interface ICourseRepository
{
    Task<Course?> GetByCodeAsync(string courseCode);
    Task<IReadOnlyList<Course>> GetAllAsync();
    Task AddAsync(Course course);
}

public interface IEnrollmentRepository
{
    Task<bool> IsEnrolledAsync(string studentId, string courseCode);
    Task<int> GetEnrollmentCountAsync(string courseCode);
    Task AddAsync(Enrollment enrollment);
    Task<IReadOnlyList<Enrollment>> GetAllAsync();
}

public interface IUserRepository
{
    Task<UserAccountRecord?> GetByEmailAsync(string email);
    Task AddAsync(UserAccountRecord user);
}
