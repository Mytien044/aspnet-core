using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace MyProject01.Web.Views
{
    public abstract class MyProject01RazorPage<TModel> : AbpRazorPage<TModel>
    {
        [RazorInject]
        public IAbpSession AbpSession { get; set; }

        protected MyProject01RazorPage()
        {
            LocalizationSourceName = MyProject01Consts.LocalizationSourceName;
        }
    }
}
