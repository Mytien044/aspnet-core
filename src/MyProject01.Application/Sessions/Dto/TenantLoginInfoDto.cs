using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using MyProject01.MultiTenancy;

namespace MyProject01.Sessions.Dto
{
    [AutoMapFrom(typeof(Tenant))]
    public class TenantLoginInfoDto : EntityDto
    {
        public string TenancyName { get; set; }

        public string Name { get; set; }
    }
}
