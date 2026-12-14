using SIMS.Core.Interfaces;
using SIMS.Core.Models;
using SIMS.Services.Validators;

namespace SIMS.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IStudentValidator _validator;

    public StudentService(IStudentRepository repository, IStudentValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<OperationResult> RegisterStudentAsync(StudentEntity student)
    {
        var validation = _validator.Validate(student);
        if (!validation.IsSuccess) return validation;

        if (await _repository.GetByIdAsync(student.StudentId) is not null)
            return OperationResult.Fail($"Student ID '{student.StudentId}' already exists.");

        await _repository.AddAsync(student);
        return OperationResult.Ok("Student registered successfully.");
    }

    public Task<PagedResult<StudentEntity>> GetStudentsAsync(int page, int pageSize, string? search) =>
        _repository.GetPagedAsync(page, pageSize, search);

    public Task<StudentEntity?> GetStudentByIdAsync(string studentId) =>
        _repository.GetByIdAsync(studentId);
}
