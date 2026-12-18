namespace CargoHub.Services.Access;

public enum AccessResult
{
    Allowed,
    Unauthorized,
    Forbidden
}

public interface IAccessService
{
    Task<AccessResult> CheckAsync(string? apiKey, string resource, string method);
}
