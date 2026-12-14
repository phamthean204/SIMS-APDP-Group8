namespace SIMS.Core.Entities;

public class Enrollment
{
    public string EnrollmentId { get; }
    public string StudentCode { get; }
    public string CourseCode { get; }
    public decimal? Grade { get; private set; }

    public Enrollment(string enrollmentId, string studentCode, string courseCode, decimal? grade = null)
    {
        EnrollmentId = enrollmentId;
        StudentCode = studentCode;
        CourseCode = courseCode;
        Grade = grade;
    }

    public void AssignGrade(decimal grade)
    {
        if (grade is < 0m or > 10m)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 0 and 10.");
        Grade = grade;
    }
}
