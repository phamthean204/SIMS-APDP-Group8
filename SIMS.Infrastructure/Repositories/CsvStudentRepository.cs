using System.Globalization;
using SIMS.Core.Interfaces;
using SIMS.Core.Models;

namespace SIMS.Infrastructure.Repositories;

public class CsvStudentRepository : IStudentRepository, IDisposable
{
    private readonly string _csvFilePath;
    private readonly ReaderWriterLockSlim _fileLock = new();
    private readonly Dictionary<string, StudentEntity> _idIndex = new(StringComparer.OrdinalIgnoreCase);
    private bool _indexLoaded;

    public CsvStudentRepository(string csvFilePath)
    {
        _csvFilePath = csvFilePath;
        EnsureCsvFileExists();
    }

    private void EnsureCsvFileExists()
    {
        if (!File.Exists(_csvFilePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_csvFilePath) ?? ".");
            File.WriteAllText(_csvFilePath, "StudentId,FullName,Email,Major,Gpa
");
        }
    }

    private void EnsureIndexLoaded()
    {
        if (_indexLoaded) return;
        using var reader = new StreamReader(_csvFilePath);
        reader.ReadLine(); // Skip CSV header
        while (reader.ReadLine() is { } line)
        {
            if (TryParseLine(line, out var student))
                _idIndex[student.StudentId] = student;
        }
        _indexLoaded = true;
    }

    public Task<StudentEntity?> GetByIdAsync(string studentId)
    {
        _fileLock.EnterReadLock();
        try
        {
            EnsureIndexLoaded();
            _idIndex.TryGetValue(studentId, out var student);
            return Task.FromResult(student);
        }
        finally
        {
            _fileLock.ExitReadLock();
        }
    }

    public async Task<PagedResult<StudentEntity>> GetPagedAsync(
        int pageNumber, int pageSize, string? searchTerm = null)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);
        int skip = (pageNumber - 1) * pageSize;
        var pageItems = new List<StudentEntity>(pageSize);
        int totalMatched = 0;

        _fileLock.EnterReadLock();
        try
        {
            using var reader = new StreamReader(_csvFilePath);
            await reader.ReadLineAsync(); // Skip header
            while (await reader.ReadLineAsync() is { } line)
            {
                if (!TryParseLine(line, out var student)) continue;

                if (!string.IsNullOrWhiteSpace(searchTerm) &&
                    !student.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) &&
                    !student.Major.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) &&
                    !student.StudentId.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (totalMatched >= skip && pageItems.Count < pageSize)
                    pageItems.Add(student);

                totalMatched++;
            }
        }
        finally
        {
            _fileLock.ExitReadLock();
        }

        return new PagedResult<StudentEntity>(pageItems, totalMatched, pageNumber, pageSize);
    }

    public async IAsyncEnumerable<StudentEntity> StreamAllAsync()
    {
        using var reader = new StreamReader(_csvFilePath);
        await reader.ReadLineAsync(); // Skip header
        while (await reader.ReadLineAsync() is { } line)
        {
            if (TryParseLine(line, out var student))
                yield return student;
        }
    }

    public async Task AddAsync(StudentEntity student)
    {
        _fileLock.EnterWriteLock();
        try
        {
            EnsureIndexLoaded();
            string csvLine = string.Create(CultureInfo.InvariantCulture,
                $"{Escape(student.StudentId)},{Escape(student.FullName)},{Escape(student.Email)},{Escape(student.Major)},{student.Gpa:F2}
");
            _idIndex[student.StudentId] = student;
            await File.AppendAllTextAsync(_csvFilePath, csvLine);
        }
        finally
        {
            _fileLock.ExitWriteLock();
        }
    }

    private static bool TryParseLine(string line, out StudentEntity student)
    {
        student = default!;
        if (string.IsNullOrWhiteSpace(line)) return false;
        var parts = line.Split(',');
        if (parts.Length < 5 || !double.TryParse(parts[4], CultureInfo.InvariantCulture, out double gpa))
            return false;

        student = new StudentEntity
        {
            StudentId = parts[0].Trim(),
            FullName = parts[1].Trim(),
            Email = parts[2].Trim(),
            Major = parts[3].Trim(),
            Gpa = gpa
        };
        return true;
    }

    private static string Escape(string value) => value.Replace(",", " ").Trim();

    public void Dispose() => _fileLock.Dispose();
}
