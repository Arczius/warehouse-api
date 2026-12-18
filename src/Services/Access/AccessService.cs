using CargoHub.Security;
using Microsoft.AspNetCore.Components;

namespace CargoHub.Services.Access;

using Data;

public class AccessService : IAccessService
{
    private readonly AppDbContext _db;

    public AccessService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AccessResult> CheckAsync(string? apiKey, string resource, string method)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return AccessResult.Unauthorized;
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.ApiKey == apiKey);

        if (user == null)
        {
            return AccessResult.Unauthorized;
        }

        var access = await _db.Accesses
            .Include(a => a.ApiEnd)
            .FirstOrDefaultAsync(a => a.UserId == apiKey && a.ApiEnd.Name.ToLower() == resource.ToLower());

        if (access == null)
        {
            return AccessResult.Forbidden;
        }

        bool allowed = method switch
        {
            "GET" => access.CanGet,
            "PUT" => access.CanPut,
            "POST" => access.CanPost,
            "DELETE" => access.CanDelete,
            _ => false
        };

        return allowed ? AccessResult.Allowed : AccessResult.Forbidden;
    }
}
