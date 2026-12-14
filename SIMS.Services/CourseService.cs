using SIMS.Core.Entities;
using SIMS.Core.Interfaces;
using SIMS.Core.Models;

namespace SIMS.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;

    public CourseService(
        ICourseRepository courseRepository,
        IStudentRepository studentRepository,
        IEnrollmentRepository enrollmentRepository)
    {
        _courseRepository = courseRepository;
        _studentRepository = studentRepository;
        _enrollmentRepository = enrollmentRepository;
    }

    public Task<IReadOnlyList<Course>> GetAllCoursesAsync() => _courseRepository.GetAllAsync();

    public async Task<OperationResult> CreateCourseAsync(Course course)
    {
        if (string.IsNullOrWhiteSpace(course.CourseCode) || string.IsNullOrWhiteSpace(course.Title))
            return OperationResult.Fail("Course code and title are required.");

        if (await _courseRepository.GetByCodeAsync(course.CourseCode) is not null)
            return OperationResult.Fail($"Course '{course.CourseCode}' already exists.");

        await _courseRepository.AddAsync(course);
        return OperationResult.Ok("Course created successfully.");
    }

    public async Task<OperationResult> AssignStudentToCourseAsync(string studentId, string courseCode)
    {
        var student = await _studentRepository.GetByIdAsync(studentId);
        if (student is null)
            return OperationResult.Fail($"Student '{studentId}' was not found.");

        var course = await _courseRepository.GetByCodeAsync(courseCode);
        if (course is null)
            return OperationResult.Fail($"Course '{courseCode}' was not found.");

        if (await _enrollmentRepository.IsEnrolledAsync(studentId, courseCode))
            return OperationResult.Fail($"Student '{studentId}' is already enrolled in '{courseCode}'.");

        int currentCount = await _enrollmentRepository.GetEnrollmentCountAsync(courseCode);
        if (currentCount >= course.MaxCapacity)
            return OperationResult.Fail($"Course '{courseCode}' is full (MaxCapacity: {course.MaxCapacity}).");

        var enrollment = new Enrollment($"ENR-{Guid.NewGuid():N}"[..12].ToUpperInvariant(), studentId, courseCode);
        await _enrollmentRepository.AddAsync(enrollment);
        return OperationResult.Ok($"Assigned {student.FullName} to {course.Title}.");
    }
}
