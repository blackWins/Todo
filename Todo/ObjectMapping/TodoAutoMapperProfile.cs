using AutoMapper;
using Todo.Entities.Books;
using Todo.Services.Dtos.Books;

namespace Todo.ObjectMapping;

public class TodoAutoMapperProfile : Profile
{
    public TodoAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        CreateMap<BookDto, CreateUpdateBookDto>();
        /* Create your AutoMapper object mappings here */
    }
}
