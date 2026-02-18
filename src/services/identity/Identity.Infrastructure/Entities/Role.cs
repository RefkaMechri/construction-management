namespace Identity.Infrastructure.Entities;

public class Role
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
}