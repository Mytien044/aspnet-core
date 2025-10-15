using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using MyProject01.Controllers;

namespace MyProject01.Web.Controllers
{
    [AbpMvcAuthorize]
    public class HomeController : MyProject01ControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}
