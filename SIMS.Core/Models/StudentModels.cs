namespace SIMS.Core.Models;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public record OperationResult(bool IsSuccess, string Message)
{
    public static OperationResult Ok(string msg = "Operation succeeded.") => new(true, msg);
    public static OperationResult Fail(string msg) => new(false, msg);
}

public class StudentEntity
{
    public string StudentId { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Major { get; init; } = string.Empty;
    public double Gpa { get; init; }
}

public record UserAccountRecord(
    string UserId,
    string FullName,
    string Email,
    string PasswordHash,
    string Role);
