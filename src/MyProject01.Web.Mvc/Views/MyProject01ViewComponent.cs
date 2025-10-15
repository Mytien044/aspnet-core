using Abp.AspNetCore.Mvc.ViewComponents;

namespace MyProject01.Web.Views
{
    public abstract class MyProject01ViewComponent : AbpViewComponent
    {
        protected MyProject01ViewComponent()
        {
            LocalizationSourceName = MyProject01Consts.LocalizationSourceName;
        }
    }
}
