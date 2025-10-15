using System;
using Abp.Domain.Entities.Auditing;

namespace MyProject01.Books
{
    public class Book : FullAuditedEntity<int>
    {
        public string Title { get; set; }           // nvarchar(256)
        public string Author { get; set; }          // nvarchar(128)
        public decimal Price { get; set; }          // money/decimal(18,2)
        public DateTime PublishDate { get; set; }
    }
}
