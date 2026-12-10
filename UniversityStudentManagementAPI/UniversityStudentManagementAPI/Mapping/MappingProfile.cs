using AutoMapper;
using UniversityStudentManagementAPI.DTO;
using UniversityStudentManagementAPI.Model;

namespace UniversityStudentManagementAPI.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentReadDto>();
        CreateMap<StudentCreateDto, Student>();
        CreateMap<StudentUpdateDto, Student>();
        
        
        CreateMap<StudentProfile , StudentProfileReadDto>();
        CreateMap<StudentProfileCreateDto, StudentProfile>();


        CreateMap<LoginDto, StudentReadDto>();
    }
}