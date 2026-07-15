namespace DuettUsers.Api.Models;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public required string Cpf { get; set; }
    public UserRole Role { get; set; }
}

public enum UserRole
{
    User,
    Administrator
}
