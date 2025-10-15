using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MyProject01.Books.Dtos;

namespace MyProject01.Books
{
    public interface IBookAppService : IApplicationService
    {
        Task<PagedResultDto<BookDto>> GetAllAsync(
            PagedAndSortedResultRequestDto input,
            string keyword = null   // <-- thêm tham số
        );

        Task<BookDto> GetAsync(EntityDto<int> input);
        Task<BookDto> CreateAsync(CreateUpdateBookDto input);
        Task<BookDto> UpdateAsync(int id, CreateUpdateBookDto input);
        Task DeleteAsync(EntityDto<int> input);
    }
}
