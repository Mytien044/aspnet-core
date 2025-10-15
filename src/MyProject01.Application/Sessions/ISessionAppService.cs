using System.Threading.Tasks;
using Abp.Application.Services;
using MyProject01.Sessions.Dto;

namespace MyProject01.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
