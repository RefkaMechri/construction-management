namespace Identity.Infrastructure.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public Guid TenantId { get; set; }

    public bool IsTemporaryPassword { get; set; } = true;
    public bool MustChangePassword { get; set; } = true;
}