namespace SIMS.Core.Entities;

public abstract class User
{
    public string UserId { get; protected set; }
    public string FullName { get; protected set; }
    public string Email { get; protected set; }
    public UserRole Role { get; protected set; }
    private string _passwordHash;

    protected User(string userId, string fullName, string email, string passwordHash, UserRole role)
    {
        UserId = userId;
        FullName = fullName;
        Email = email;
        _passwordHash = passwordHash;
        Role = role;
    }

    public string PasswordHash => _passwordHash;

    public bool VerifyPassword(string hashedInput) => _passwordHash == hashedInput;

    public abstract IReadOnlyCollection<string> GetPermissions();
}
