using NessTest.Server.Models;

namespace NessTest.Server.Services.Interfaces
{
    public interface IRolesService
    {
        // Get all Roles
        IList<RoleItem> GetAllRoles();
        RoleItem GetRoleByCode(int code);
    }
}
