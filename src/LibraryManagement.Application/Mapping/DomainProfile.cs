using AutoMapper;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Mapping;

public class DomainProfile : Profile
{
    public DomainProfile()
    {
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<Class, ClassDto>().ReverseMap();
    }
}


