using SIMS.Core.Entities;
using SIMS.Core.Interfaces;

namespace SIMS.Infrastructure.Repositories;

public class CsvCourseRepository : ICourseRepository, IDisposable
{
    private readonly string _csvFilePath;
    private readonly ReaderWriterLockSlim _lock = new();

    public CsvCourseRepository(string csvFilePath)
    {
        _csvFilePath = csvFilePath;
        if (!File.Exists(_csvFilePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_csvFilePath) ?? ".");
            File.WriteAllText(_csvFilePath, "CourseCode,Title,Credits,MaxCapacity,InstructorId
");
        }
    }

    public async Task<IReadOnlyList<Course>> GetAllAsync()
    {
        var courses = new List<Course>();
        _lock.EnterReadLock();
        try
        {
            using var reader = new StreamReader(_csvFilePath);
            await reader.ReadLineAsync();
            while (await reader.ReadLineAsync() is { } line)
            {
                var parts = line.Split(',');
                if (parts.Length >= 5 &&
                    int.TryParse(parts[2], out int credits) &&
                    int.TryParse(parts[3], out int capacity))
                {
                    courses.Add(new Course(parts[0].Trim(), parts[1].Trim(), credits, capacity, parts[4].Trim()));
                }
            }
        }
        finally
        {
            _lock.ExitReadLock();
        }
        return courses;
    }

    public async Task<Course?> GetByCodeAsync(string courseCode)
    {
        var all = await GetAllAsync();
        return all.FirstOrDefault(c => c.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase));
    }

    public async Task AddAsync(Course course)
    {
        _lock.EnterWriteLock();
        try
        {
            string line = $"{course.CourseCode},{course.Title.Replace(",", " ")},{course.Credits},{course.MaxCapacity},{course.InstructorId}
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
