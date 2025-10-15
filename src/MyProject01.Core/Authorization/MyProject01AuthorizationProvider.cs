using System.Linq;
using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;

namespace MyProject01.Authorization
{
    public class MyProject01AuthorizationProvider : AuthorizationProvider
    {
        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            var pages = context.GetPermissionOrNull(PermissionNames.Pages)
                       ?? context.CreatePermission(PermissionNames.Pages, L("Pages"));

            // Tenants (Host-only)
            pages.CreateChildPermission(
                PermissionNames.Pages_Tenants,
                L("Tenants"),
                multiTenancySides: MultiTenancySides.Host
            );

            // Administration group
            var admin = context.GetPermissionOrNull(PermissionNames.Pages_Administration)
                       ?? pages.CreateChildPermission(PermissionNames.Pages_Administration, L("Administration"));

            admin.CreateChildPermission(PermissionNames.Pages_Roles, L("Roles"));
            admin.CreateChildPermission(PermissionNames.Pages_Users, L("Users"));
            admin.CreateChildPermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));

            // Books (quyền custom của bạn)
            pages.CreateChildPermission(PermissionNames.Pages_Books_Manage, L("BooksManage"));
        }

        private static ILocalizableString L(string name)
            => new LocalizableString(name, MyProject01Consts.LocalizationSourceName);
    }
}
