using System.Collections.Generic;
using MyProject01.Roles.Dto;

namespace MyProject01.Web.Models.Common
{
    public interface IPermissionsEditViewModel
    {
        List<FlatPermissionDto> Permissions { get; set; }
    }
}