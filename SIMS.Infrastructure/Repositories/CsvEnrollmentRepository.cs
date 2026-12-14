using SIMS.Core.Entities;
using SIMS.Core.Interfaces;

namespace SIMS.Infrastructure.Repositories;

public class CsvEnrollmentRepository : IEnrollmentRepository, IDisposable
{
    private readonly string _csvFilePath;
    private readonly ReaderWriterLockSlim _lock = new();

    public CsvEnrollmentRepository(string csvFilePath)
    {
        _csvFilePath = csvFilePath;
        if (!File.Exists(_csvFilePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_csvFilePath) ?? ".");
            File.WriteAllText(_csvFilePath, "EnrollmentId,StudentCode,CourseCode,Grade
");
        }
    }

    public async Task<IReadOnlyList<Enrollment>> GetAllAsync()
    {
        var list = new List<Enrollment>();
        _lock.EnterReadLock();
        try
        {
            using var reader = new StreamReader(_csvFilePath);
            await reader.ReadLineAsync();
            while (await reader.ReadLineAsync() is { } line)
            {
                var parts = line.Split(',');
                if (parts.Length >= 3)
                {
                    decimal? grade = parts.Length >= 4 && decimal.TryParse(parts[3], out decimal g) ? g : null;
                    list.Add(new Enrollment(parts[0].Trim(), parts[1].Trim(), parts[2].Trim(), grade));
                }
            }
        }
        finally
        {
            _lock.ExitReadLock();
        }
        return list;
    }

    public async Task<bool> IsEnrolledAsync(string studentId, string courseCode)
    {
        var all = await GetAllAsync();
        return all.Any(e =>
            e.StudentCode.Equals(studentId, StringComparison.OrdinalIgnoreCase) &&
            e.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<int> GetEnrollmentCountAsync(string courseCode)
    {
        var all = await GetAllAsync();
        return all.Count(e => e.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase));
    }

    public async Task AddAsync(Enrollment enrollment)
    {
        _lock.EnterWriteLock();
        try
        {
            string line = $"{enrollment.EnrollmentId},{enrollment.StudentCode},{enrollment.CourseCode},{enrollment.Grade}
";
            await File.AppendAllTextAsync(_csvFilePath, line);
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public void Dispose() => _lock.Dispose();
}
