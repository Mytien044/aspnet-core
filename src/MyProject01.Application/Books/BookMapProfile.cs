using AutoMapper;
using MyProject01.Books;
using MyProject01.Books.Dtos;

namespace MyProject01.Books
{
    public class BookMapProfile : Profile
    {
        public BookMapProfile()
        {
            CreateMap<Book, BookDto>();
            CreateMap<CreateUpdateBookDto, Book>();
        }
    }
}
