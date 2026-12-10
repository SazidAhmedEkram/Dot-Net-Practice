using AutoMapper;
using UserManagement.DTOs;
using UserManagement.Models;

namespace UserManagement.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserReadDTO>();
        CreateMap<UserCreateDto, User>();
        CreateMap<UserUpdateDto, User>();
        CreateMap<UserProfile, ProfileDto>();
        CreateMap<ProfileCreateDto, UserProfile>();
    }
}