using System.Diagnostics;
using SIMS.Core.Models;
using SIMS.Infrastructure.Repositories;
using Xunit;

namespace SIMS.Tests.Integration;

public class CsvStudentRepositoryTests : IDisposable
{
    private readonly string _tempCsvPath;
    private readonly CsvStudentRepository _repo;

    public CsvStudentRepositoryTests()
    {
        _tempCsvPath = Path.Combine(Path.GetTempPath(), $"sims_test_{Guid.NewGuid():N}.csv");
        _repo = new CsvStudentRepository(_tempCsvPath);
    }

    [Fact]
    public async Task AddAndRetrieve_PersistsRecordToCsvFile()
    {
        var student = new StudentEntity
        {
            StudentId = "STU-9001",
            FullName = "Tran Quoc Bao",
            Email = "bao.tq@uni.edu.vn",
            Major = "Data Science",
            Gpa = 3.55
        };

        await _repo.AddAsync(student);
        var loaded = await _repo.GetByIdAsync("STU-9001");

        Assert.NotNull(loaded);
        Assert.Equal("Tran Quoc Bao", loaded!.FullName);
        Assert.Equal(3.55, loaded.Gpa);
    }

    [Fact]
    public async Task GetPagedAsync_100kRows_CompletesUnder500ms()
    {
        await using (var writer = new StreamWriter(_tempCsvPath, append: false))
        {
            await writer.WriteLineAsync("StudentId,FullName,Email,Major,Gpa");
            for (int i = 1; i <= 100_000; i++)
            {
                string major = (i % 5 == 0) ? "Computer Science" : "Software Engineering";
                await writer.WriteLineAsync($"STU-{i:D6},Student {i},s{i}@uni.edu.vn,{major},3.50");
            }
        }

        var sw = Stopwatch.StartNew();
        var page = await _repo.GetPagedAsync(pageNumber: 500, pageSize: 10, searchTerm: "Computer Science");
        sw.Stop();

        Assert.Equal(20_000, page.TotalCount);
        Assert.Equal(10, page.Items.Count);
        Assert.True(sw.ElapsedMilliseconds < 500, $"Expected < 500ms, actual: {sw.ElapsedMilliseconds}ms");
    }

    [Fact]
    public async Task ConcurrentReadsAndWrites_ThreadSafe()
    {
        var writers = Enumerable.Range(1, 5).Select(i => _repo.AddAsync(new StudentEntity
        {
            StudentId = $"STU-CON-{i}",
            FullName = $"Concurrent User {i}",
            Email = $"c{i}@uni.edu.vn",
            Major = "IT",
            Gpa = 3.40
        }));

        var readers = Enumerable.Range(1, 10).Select(_ => _repo.GetPagedAsync(1, 10));

        await Task.WhenAll(writers.Concat<Task>(readers));

        var check = await _repo.GetByIdAsync("STU-CON-5");
        Assert.NotNull(check);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        var result = await _repo.GetByIdAsync("STU-DOES-NOT-EXIST");
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_EscapesCommasInFields()
    {
        await _repo.AddAsync(new StudentEntity
        {
            StudentId = "STU-COMMA",
            FullName = "Nguyen, Van A",
            Email = "vana@uni.edu.vn",
            Major = "Computer Science",
            Gpa = 3.70
        });

        var loaded = await _repo.GetByIdAsync("STU-COMMA");
        Assert.NotNull(loaded);
        Assert.Equal("Nguyen  Van A", loaded!.FullName);
    }

    [Fact]
    public async Task StreamAllAsync_YieldsAllStoredStudents()
    {
        await _repo.AddAsync(new StudentEntity { StudentId = "S1", FullName = "A", Email = "a@u.vn", Major = "CS", Gpa = 3.1 });
        await _repo.AddAsync(new StudentEntity { StudentId = "S2", FullName = "B", Email = "b@u.vn", Major = "SE", Gpa = 3.9 });

        int count = 0;
        await foreach (var _ in _repo.StreamAllAsync())
            count++;

        Assert.Equal(2, count);
    }

    public void Dispose()
    {
        _repo.Dispose();
        if (File.Exists(_tempCsvPath)) File.Delete(_tempCsvPath);
    }
}
