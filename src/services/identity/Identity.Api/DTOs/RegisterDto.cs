namespace Identity.Api.DTOs;

public record RegisterDto(string Email, string Password, string FullName, Guid TenantId);