namespace SIMS.Core.Entities;

public class Student : User
{
    private double _gpa;
    public string StudentCode => UserId;
    public string Major { get; private set; }
    public int EnrollmentYear { get; private set; }
    public AcademicRecord Record { get; }

    public double Gpa
    {
        get => _gpa;
        set
        {
            if (value < 0.0 || value > 4.0)
                throw new ArgumentOutOfRangeException(nameof(value), "GPA must be between 0.0 and 4.0.");
            _gpa = value;
            Record?.UpdateGpa(value);
        }
    }

    public Student(string id, string name, string email, string hash, string major, double gpa, int enrollmentYear = 2024)
        : base(id, name, email, hash, UserRole.Student)
    {
        Major = major;
        EnrollmentYear = enrollmentYear;
        Record = new AcademicRecord(gpa, 0);
        Gpa = gpa;
    }

    public override IReadOnlyCollection<string> GetPermissions() =>
        new[] { "ViewOwnProfile", "ViewEnrolledCourses", "ViewGrades" };
}
