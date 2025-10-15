namespace MyProject01.Authorization
{
    public static class PermissionNames
    {
        public const string Pages = "Pages";

        // Nhóm Administration
        public const string Pages_Administration = "Pages.Administration";
        public const string Pages_Roles = "Pages.Roles";
        public const string Pages_Users = "Pages.Users";
        public const string Pages_Users_Activation = "Pages.Users.Activation";
        public const string Pages_Tenants = "Pages.Tenants";   // dùng cho TenantAppService (chỉ Host)

        // Quyền bạn tự thêm trước đó
        public const string Pages_Books_Manage = "Pages.Books.Manage";
        public const string Pages_Books = "Pages.Books";

    }
}
