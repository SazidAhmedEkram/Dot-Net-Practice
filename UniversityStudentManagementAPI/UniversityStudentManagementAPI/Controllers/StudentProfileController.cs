using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityStudentManagementAPI.DTO;
using UniversityStudentManagementAPI.EF;
using UniversityStudentManagementAPI.Model;

namespace UniversityStudentManagementAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class StudentProfileController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly AppDbContext _context;

    public StudentProfileController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet("studentProfile/{studentId}")]
    public async Task<IActionResult> GetStudentProfile([FromRoute] Guid studentId)
    {
        var student = await _context.students.FirstOrDefaultAsync(s => s.Id == studentId);
        if (student == null)
        {
            return NotFound(new
            {
                Message = "Student not found"
            });
        }

        var existingProfile = await _context.studentProfiles
            .FirstOrDefaultAsync(s => s.StudentId == studentId);
        if (existingProfile == null)
        {
            return NotFound(new
            {
                Message = "Student Profile is not created"
            });
        }

        var dto = _mapper.Map<StudentProfileReadDto>(existingProfile);
        return Ok(dto);
    }

    [HttpPost("studentProfile")]
    public async Task<IActionResult> CreateStudentProfile([FromBody] StudentProfileCreateDto dto)
    {
        var student = await _context.students.FirstOrDefaultAsync(s => s.Id == dto.StudentId);
        if (student == null)
        {
            return NotFound(new
            {
                Message = "Student not found"
            });
        }

        var existingProfile = await _context.studentProfiles
            .FirstOrDefaultAsync(s => s.StudentId == dto.StudentId);
        if (existingProfile != null)
        {
            return BadRequest(new
            {
                Message = "Profile already exists"
            });
        }

        var studentDto = _mapper.Map<StudentProfile>(dto);
        await _context.studentProfiles.AddAsync(studentDto);
        await _context.SaveChangesAsync();
        var readDto = _mapper.Map<StudentProfileReadDto>(studentDto);
        return Ok(readDto);
    }
}