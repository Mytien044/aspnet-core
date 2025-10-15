using System.Threading.Tasks;
using MyProject01.Configuration.Dto;

namespace MyProject01.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
