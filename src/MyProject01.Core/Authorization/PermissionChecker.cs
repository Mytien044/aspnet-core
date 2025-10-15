using Abp.Authorization;
using MyProject01.Authorization.Roles;
using MyProject01.Authorization.Users;

namespace MyProject01.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}
