using Abp.Application.Services;
using MyProject01.MultiTenancy.Dto;

namespace MyProject01.MultiTenancy
{
    public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
    {
    }
}

