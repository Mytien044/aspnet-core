using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.Application.Services;
using Microsoft.EntityFrameworkCore;
using MyProject01.Authorization;
using MyProject01.Books.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Abp.Extensions;            // để dùng IsNullOrWhiteSpace()
using System.Linq.Dynamic.Core;  // để OrderBy("Id desc") hoạt động

using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.Application.Services;
using Microsoft.EntityFrameworkCore;
using MyProject01.Authorization;
using MyProject01.Books.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Abp.Extensions;            // để dùng IsNullOrWhiteSpace()
using System.Linq.Dynamic.Core;  // để OrderBy("Id desc") hoạt động

namespace MyProject01.Books
{
    [AbpAuthorize(PermissionNames.Pages_Books_Manage)]
    public class BookAppService : ApplicationService, IBookAppService
    {
        private readonly IRepository<Book, int> _repo;
        private readonly IMapper _mapper;

        public BookAppService(IRepository<Book, int> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // ✅ Bổ sung tham số keyword để hỗ trợ tìm kiếm
        public async Task<PagedResultDto<BookDto>> GetAllAsync(
            PagedAndSortedResultRequestDto input, string keyword = null)
        {
            // Lọc theo keyword nếu có (tìm trong Title hoặc Author)
            var query = _repo.GetAll()
                             .WhereIf(!keyword.IsNullOrWhiteSpace(),
                                      x => x.Title.Contains(keyword) || x.Author.Contains(keyword));

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(input.Sorting.IsNullOrEmpty() ? "Id desc" : input.Sorting)
                .PageBy(input)
                .ProjectTo<BookDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new PagedResultDto<BookDto>(total, items);
        }

        public async Task<BookDto> GetAsync(EntityDto<int> input)
        {
            var entity = await _repo.GetAsync(input.Id);
            return _mapper.Map<BookDto>(entity);
        }

        public async Task<BookDto> CreateAsync(CreateUpdateBookDto input)
        {
            var entity = _mapper.Map<Book>(input);
            var id = await _repo.InsertAndGetIdAsync(entity);
            var created = await _repo.GetAsync(id);
            return _mapper.Map<BookDto>(created);
        }

        public async Task<BookDto> UpdateAsync(int id, CreateUpdateBookDto input)
        {
            var entity = await _repo.GetAsync(id);
            _mapper.Map(input, entity);
            return _mapper.Map<BookDto>(entity);
        }

        public async Task DeleteAsync(EntityDto<int> input)
        {
            await _repo.DeleteAsync(input.Id);
        }
    }
}

