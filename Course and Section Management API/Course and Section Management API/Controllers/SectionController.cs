using AutoMapper;
using Course_and_Section_Management_API.DTO;
using Course_and_Section_Management_API.EF;
using Course_and_Section_Management_API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Guard;

namespace Course_and_Section_Management_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SectionController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper  _mapper;

    public SectionController(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }


    [HttpGet("courseId/{courseId}")]
    
    public async Task<IActionResult> getSections(Guid courseId)
    {
        var sec = await _dbContext.Sections.Where(s => s.CourseId == courseId).ToListAsync();
        return Ok(_mapper.Map<List<SectionReadDto>>(sec));
    }

    [HttpPost]
    [SessionAuthorizer]
    public async Task<IActionResult> createSection(SectionCreateDto dto)
    {
        var courseExist = await _dbContext.Courses
            .AnyAsync(c => c.Id == dto.CourseId);

        if (!courseExist)
        {
            return NotFound(new { message = "Course not found." });
        }
        
        var sec = _mapper.Map<Section>(dto);
        await _dbContext.Sections.AddAsync(sec);
        await _dbContext.SaveChangesAsync();
        return Ok(_mapper.Map<SectionReadDto>(sec));
    }

    [HttpPut("{id}")]
    [SessionAuthorizer]
    public async Task<IActionResult> updateSection(Guid id, SectionUpdateDto dto)
    {
        var exist = await _dbContext.Sections.FirstOrDefaultAsync(
            s => s.Id == id
            );

        if (exist == null)
        {
            return NotFound(
                new { message = "Section not found." }
                );
        }

        _mapper.Map(dto, exist);
        await _dbContext.SaveChangesAsync();
        return Ok(_mapper.Map<SectionReadDto>(exist));
    }

    [HttpDelete("{id}")]
    [SessionAuthorizer]
    public async Task<IActionResult> deleteSection(Guid id)
    {
        var exist = await _dbContext.Sections.FirstOrDefaultAsync(s => s.Id == id
        );

        if (exist == null)
        {
            return NotFound(new {message = "Section not found." });
        }

        _dbContext.Sections.Remove(exist);
        await _dbContext.SaveChangesAsync();
        return Ok(_mapper.Map<SectionReadDto>(exist));
    }
    
}