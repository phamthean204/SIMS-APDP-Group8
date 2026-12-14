namespace SIMS.Core.Entities;

public class Administrator : User
{
    public Administrator(string id, string name, string email, string hash)
        : base(id, name, email, hash, UserRole.Administrator)
    {
    }

    public override IReadOnlyCollection<string> GetPermissions() =>
        new[] { "ManageStudents", "ManageCourses", "AssignCourses", "ExportCsv", "FullAccess" };
}
