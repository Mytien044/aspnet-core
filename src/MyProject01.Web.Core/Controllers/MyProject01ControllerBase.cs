using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace MyProject01.Controllers
{
    public abstract class MyProject01ControllerBase: AbpController
    {
        protected MyProject01ControllerBase()
        {
            LocalizationSourceName = MyProject01Consts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
