using System;
using System.Linq; // Where/Contains
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Web.Models; // [DontWrapResult]
using Microsoft.AspNetCore.Mvc;
using MyProject01.Authorization;
using MyProject01.Books;
using MyProject01.Books.Dtos;
using MyProject01.Controllers;

namespace MyProject01.Web.Controllers
{
    [AbpMvcAuthorize(PermissionNames.Pages_Books_Manage)]
    public class BooksController : MyProject01ControllerBase
    {
        private readonly IBookAppService _service;
        public BooksController(IBookAppService service) => _service = service;

        // ===== Trang danh sách (server render) =====
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _service.GetAllAsync(
                new PagedAndSortedResultRequestDto { MaxResultCount = 1000 }
            );
            return View(result.Items); // model: List<BookDto>
        }

        // ===== Tạo mới =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUpdateBookDto input)
        {
            await _service.CreateAsync(input);
            return RedirectToAction("Index");
        }

        // ===== Cập nhật =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, CreateUpdateBookDto input)
        {
            await _service.UpdateAsync(id, input);
            return RedirectToAction("Index");
        }

        // ===== Xóa =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(new EntityDto<int>(id));
            return RedirectToAction("Index");
        }

        // ===== JSON cho JS gọi Controller (không qua AppService HTTP) =====
        // Trả MẢNG JSON thuần để front-end .map() được
        [HttpGet]
        [Produces("application/json")]
        [DontWrapResult] // chặn ABP bọc { result: ... }
        public async Task<JsonResult> List(string keyword = null)
        {
            // Lấy tất cả qua AppService (giữ nguyên chữ ký service hiện có)
            var result = await _service.GetAllAsync(
                new PagedAndSortedResultRequestDto { MaxResultCount = 1000 }
            );

            // Lọc nhẹ ở controller nếu có keyword
            var items = result.Items.AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                items = items.Where(b =>
                    (b.Title ?? string.Empty).Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (b.Author ?? string.Empty).Contains(keyword, StringComparison.OrdinalIgnoreCase)
                );
            }

            // Trả về mảng JSON thuần
            return Json(items.ToList());

        }
    }
}
