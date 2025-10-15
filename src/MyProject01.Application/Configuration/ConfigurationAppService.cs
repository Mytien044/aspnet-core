using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Runtime.Session;
using MyProject01.Configuration.Dto;

namespace MyProject01.Configuration
{
    [AbpAuthorize]
    public class ConfigurationAppService : MyProject01AppServiceBase, IConfigurationAppService
    {
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
    }
}
