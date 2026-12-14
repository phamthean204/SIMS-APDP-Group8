namespace SIMS.Core.Entities;

public class Course
{
    public string CourseCode { get; }
    public string Title { get; private set; }
    public int Credits { get; private set; }
    public int MaxCapacity { get; private set; }
    public string InstructorId { get; private set; }

    private readonly List<string> _enrolledStudentIds = new();
    public IReadOnlyList<string> EnrolledStudentIds => _enrolledStudentIds;

    public Course(string courseCode, string title, int credits = 3, int maxCapacity = 40, string instructorId = "FAC-001")
    {
        CourseCode = courseCode;
        Title = title;
        Credits = credits;
        MaxCapacity = maxCapacity;
        InstructorId = instructorId;
    }

    public bool HasAvailableSeat() => _enrolledStudentIds.Count < MaxCapacity;

    public bool AssignStudent(string studentId)
    {
        if (!HasAvailableSeat()) return false;
        if (_enrolledStudentIds.Contains(studentId, StringComparer.OrdinalIgnoreCase)) return false;
        _enrolledStudentIds.Add(studentId);
        return true;
    }
}
