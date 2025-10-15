using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MyProject01.EntityFrameworkCore;
using MyProject01.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace MyProject01.Web.Tests
{
    [DependsOn(
        typeof(MyProject01WebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class MyProject01WebTestModule : AbpModule
    {
        public MyProject01WebTestModule(MyProject01EntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MyProject01WebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(MyProject01WebMvcModule).Assembly);
        }
    }
}