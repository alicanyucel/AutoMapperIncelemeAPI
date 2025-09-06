using AutoMapper;
using AutoMapperIncelemeAPI.Dtos;
using AutoMapperIncelemeAPI.Models;

namespace AutoMapperIncelemeAPI.Profiles;

public class MappingProfile:Profile
{
    public MappingProfile()
    {
       CreateMap<CreateProductDto,Product>().ReverseMap();
       CreateMap<UpdateProductDto,Product>().ReverseMap();
    }
}
