using Course_and_Section_Management_API.Model;
using AutoMapper;
using Course_and_Section_Management_API.DTO;

namespace Course_and_Section_Management_API.Mapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Course, CourseReadDto>();
        CreateMap<CourseUpdateDto, Course>();
        CreateMap<CourseCreateDto, Course>();
        
        CreateMap<Course, CourseSectionDto>();

        CreateMap<Section, SectionReadDto>();
        CreateMap<SectionCreateDto, Section>();
        CreateMap<SectionUpdateDto, Section>();

        CreateMap<Course, CourseSectionDto>();
    }
}