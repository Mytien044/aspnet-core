using System.Collections.Generic;
using MyProject01.Roles.Dto;

namespace MyProject01.Web.Models.Users
{
    public class UserListViewModel
    {
        public IReadOnlyList<RoleDto> Roles { get; set; }
    }
}
