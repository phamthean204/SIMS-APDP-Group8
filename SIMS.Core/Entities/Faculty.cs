namespace SIMS.Core.Entities;

public class Faculty : User
{
    public string Department { get; private set; }
    private readonly List<string> _assignedCourseCodes = new();
    public IReadOnlyList<string> AssignedCourseCodes => _assignedCourseCodes;

    public Faculty(string id, string name, string email, string hash, string department)
        : base(id, name, email, hash, UserRole.Faculty)
    {
        Department = department;
    }

    public void AssignCourse(string courseCode)
    {
        if (!_assignedCourseCodes.Contains(courseCode, StringComparer.OrdinalIgnoreCase))
            _assignedCourseCodes.Add(courseCode);
    }

    public override IReadOnlyCollection<string> GetPermissions() =>
        new[] { "ViewAssignedCourses", "ViewClassRoster", "RecordGrades", "QueryStudents" };
}
