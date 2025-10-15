using System.Threading.Tasks;
using Abp.Application.Services;
using MyProject01.Authorization.Accounts.Dto;

namespace MyProject01.Authorization.Accounts
{
    public interface IAccountAppService : IApplicationService
    {
        Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

        Task<RegisterOutput> Register(RegisterInput input);
    }
}
