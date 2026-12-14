using SIMS.Core.Interfaces;
using SIMS.Core.Models;

namespace SIMS.Infrastructure.Repositories;

public class CsvUserRepository : IUserRepository, IDisposable
{
    private readonly string _csvFilePath;
    private readonly ReaderWriterLockSlim _lock = new();

    public CsvUserRepository(string csvFilePath)
    {
        _csvFilePath = csvFilePath;
        if (!File.Exists(_csvFilePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_csvFilePath) ?? ".");
            File.WriteAllText(_csvFilePath, "UserId,FullName,Email,PasswordHash,Role
");
        }
    }

    public async Task<UserAccountRecord?> GetByEmailAsync(string email)
    {
        _lock.EnterReadLock();
        try
        {
            using var reader = new StreamReader(_csvFilePath);
            await reader.ReadLineAsync();
            while (await reader.ReadLineAsync() is { } line)
            {
                var parts = line.Split(',');
                if (parts.Length >= 5 && parts[2].Trim().Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    return new UserAccountRecord(
                        parts[0].Trim(),
                        parts[1].Trim(),
                        parts[2].Trim(),
                        parts[3].Trim(),
                        parts[4].Trim());
                }
            }
        }
        finally
        {
            _lock.ExitReadLock();
        }
        return null;
    }

    public async Task AddAsync(UserAccountRecord user)
    {
        _lock.EnterWriteLock();
        try
        {
            string line = $"{user.UserId},{user.FullName},{user.Email},{user.PasswordHash},{user.Role}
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
