using System;
using Abp.Application.Services.Dto;

namespace MyProject01.Books.Dtos
{
    public class BookDto : EntityDto<int>
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
