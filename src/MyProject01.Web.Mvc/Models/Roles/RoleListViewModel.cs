using System.Collections.Generic;
using MyProject01.Roles.Dto;

namespace MyProject01.Web.Models.Roles
{
    public class RoleListViewModel
    {
        public IReadOnlyList<PermissionDto> Permissions { get; set; }
    }
}
