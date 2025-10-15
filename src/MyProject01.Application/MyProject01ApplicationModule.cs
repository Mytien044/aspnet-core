using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MyProject01.Authorization;

namespace MyProject01
{
    [DependsOn(
        typeof(MyProject01CoreModule), 
        typeof(AbpAutoMapperModule))]
    public class MyProject01ApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<MyProject01AuthorizationProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(MyProject01ApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
            );
        }
    }
}
