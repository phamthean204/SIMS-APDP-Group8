namespace SIMS.Core.Entities;

public class AcademicRecord
{
    public string RecordId { get; }
    public double CumulativeGpa { get; private set; }
    public int CompletedCredits { get; private set; }

    internal AcademicRecord(double gpa, int credits)
    {
        RecordId = $"REC-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        CumulativeGpa = gpa;
        CompletedCredits = credits;
    }

    public void UpdateGpa(double newGpa)
    {
        if (newGpa is < 0.0 or > 4.0)
            throw new ArgumentOutOfRangeException(nameof(newGpa), "GPA must be between 0.0 and 4.0.");
        CumulativeGpa = newGpa;
    }

    public void AddCredits(int credits)
    {
        if (credits < 0)
            throw new ArgumentOutOfRangeException(nameof(credits), "Credits cannot be negative.");
        CompletedCredits += credits;
    }
}
