using System.Linq;
using Microsoft.EntityFrameworkCore;
using Abp.Authorization;
using Abp.Authorization.Roles;
using Abp.Authorization.Users;
using Abp.MultiTenancy;
using MyProject01.Authorization;
using MyProject01.Authorization.Roles;
using MyProject01.Authorization.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace MyProject01.EntityFrameworkCore.Seed.Host
{
    public class HostRoleAndUserCreator
    {
        private readonly MyProject01DbContext _context;

        public HostRoleAndUserCreator(MyProject01DbContext context)
        {
            _context = context;
        }

        public void Create()
        {
            CreateHostRoleAndUsers();
        }

        private void CreateHostRoleAndUsers()
        {
            // Admin role for host
            var adminRoleForHost = _context.Roles
                .IgnoreQueryFilters()
                .FirstOrDefault(r => r.TenantId == null && r.Name == StaticRoleNames.Host.Admin);

            if (adminRoleForHost == null)
            {
                adminRoleForHost = _context.Roles
                    .Add(new Role(
                        tenantId: null,
                        displayName: StaticRoleNames.Host.Admin,
                        name: StaticRoleNames.Host.Admin)
                    {
                        IsStatic = true,
                        IsDefault = true
                    }).Entity;

                _context.SaveChanges();
            }

            // Grant all missing host permissions to Admin
            var grantedPermissions = _context.Permissions
                .IgnoreQueryFilters()
                .OfType<RolePermissionSetting>()
                .Where(p => p.TenantId == null && p.RoleId == adminRoleForHost.Id)
                .Select(p => p.Name)
                .ToList();

            var permissions = PermissionFinder
                .GetAllPermissions(new MyProject01AuthorizationProvider())
                .Where(p => p.MultiTenancySides.HasFlag(MultiTenancySides.Host)
                            && !grantedPermissions.Contains(p.Name))
                .ToList();

            if (permissions.Any())
            {
                _context.Permissions.AddRange(
                    permissions.Select(permission => new RolePermissionSetting
                    {
                        TenantId = null,
                        Name = permission.Name,
                        IsGranted = true,
                        RoleId = adminRoleForHost.Id
                    })
                );
                _context.SaveChanges();
            }

            // (Optional) Đảm bảo quyền tùy biến Pages_Books_Manage cũng được cấp cho Admin host
            if (!_context.Permissions.IgnoreQueryFilters()
                    .OfType<RolePermissionSetting>()
                    .Any(p => p.TenantId == null
                           && p.RoleId == adminRoleForHost.Id
                           && p.Name == PermissionNames.Pages_Books_Manage))
            {
                _context.Permissions.Add(new RolePermissionSetting
                {
                    TenantId = null,
                    Name = PermissionNames.Pages_Books_Manage,
                    IsGranted = true,
                    RoleId = adminRoleForHost.Id   // <-- sửa tên biến đúng
                });
                _context.SaveChanges();
            }

            // Admin user for host
            var adminUserForHost = _context.Users
                .IgnoreQueryFilters()
                .FirstOrDefault(u => u.TenantId == null && u.UserName == AbpUserBase.AdminUserName);

            if (adminUserForHost == null)
            {
                var user = new User
                {
                    TenantId = null,
                    UserName = AbpUserBase.AdminUserName,
                    Name = "admin",
                    Surname = "admin",
                    EmailAddress = "admin@aspnetboilerplate.com",
                    IsEmailConfirmed = true,
                    IsActive = true
                };

                user.Password = new PasswordHasher<User>(
                    new OptionsWrapper<PasswordHasherOptions>(new PasswordHasherOptions())
                ).HashPassword(user, "123qwe");
                user.SetNormalizedNames();

                adminUserForHost = _context.Users.Add(user).Entity;
                _context.SaveChanges();

                // Assign Admin role to admin user
                _context.UserRoles.Add(new UserRole(null, adminUserForHost.Id, adminRoleForHost.Id));
                _context.SaveChanges();
            }
        }
    }
}
