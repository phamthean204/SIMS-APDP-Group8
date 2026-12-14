using System.Text.RegularExpressions;
using SIMS.Core.Models;

namespace SIMS.Services.Validators;

public interface IStudentValidator
{
    OperationResult Validate(StudentEntity student);
}

public class StudentValidator : IStudentValidator
{
    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public OperationResult Validate(StudentEntity student)
    {
        if (string.IsNullOrWhiteSpace(student.StudentId))
            return OperationResult.Fail("Student ID is required.");
        if (string.IsNullOrWhiteSpace(student.FullName))
            return OperationResult.Fail("Full name is required.");
        if (!EmailPattern.IsMatch(student.Email))
            return OperationResult.Fail("Invalid email format.");
        if (student.Gpa is < 0.0 or > 4.0)
            return OperationResult.Fail("GPA must be between 0.0 and 4.0.");
        return OperationResult.Ok();
    }
}
