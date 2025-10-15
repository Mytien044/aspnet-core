using System;
using System.ComponentModel.DataAnnotations;

namespace MyProject01.Books.Dtos
{
    public class CreateUpdateBookDto
    {
        [Required, MaxLength(256)]
        public string Title { get; set; }

        [Required, MaxLength(128)]
        public string Author { get; set; }

        [Range(0, 9999999)]
        public decimal Price { get; set; }

        public DateTime PublishDate { get; set; }
    }
}
