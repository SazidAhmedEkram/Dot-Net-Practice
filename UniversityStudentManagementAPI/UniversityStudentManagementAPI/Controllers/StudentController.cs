using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityStudentManagementAPI.DTO;
using UniversityStudentManagementAPI.EF;
using UniversityStudentManagementAPI.Guard;
using UniversityStudentManagementAPI.Model;

namespace UniversityStudentManagementAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentController : ControllerBase
{
    private readonly AppDbContext _Context;
    private readonly IMapper _mapper;
    public StudentController(AppDbContext context, IMapper mapper)
    {
        _Context = context;
        _mapper = mapper;
    }

    [HttpGet]
    [SessionAuthorizer]
    public async Task<IActionResult> GetStudent()
    {
        var students = await _Context.students.ToListAsync();
        var studentDto = _mapper.Map<List<StudentReadDto>>(students);
        return Ok(studentDto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetStudent(Guid id)
    {
        var student = await _Context.students.FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }
        var studentDto = _mapper.Map<StudentReadDto>(student);
        return Ok(studentDto);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateStudent(StudentCreateDto dto)
    {
        var existingStudent = await _Context.students
            .AnyAsync(s => s.Email == dto.Email);
        if (existingStudent)
        {
            return BadRequest(new 
                {Message = "Student already exists"}
            );
        }
        
            
        var studentDto = _mapper.Map<Student>(dto);
        await _Context.students.AddAsync(studentDto);
        await _Context.SaveChangesAsync();
        return Ok(studentDto);
    }

    [HttpPut("id/{id}")]
    public async Task<IActionResult> UpdateStudent(Guid id, StudentUpdateDto dto)
    {
        var existStudent = await _Context.students.FirstOrDefaultAsync(s => s.Id == id);
        if (existStudent == null)
        {
            return NotFound(new
            {
                Message = "Student not found"
            });
        }
        // Update existing student... Not Creating the new student
        _mapper.Map(dto, existStudent);
        await _Context.SaveChangesAsync();
        
        var studentDto = _mapper.Map<StudentReadDto>(existStudent);
        return Ok(studentDto);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(Guid id)
    {
        var existingStudent = await _Context.students.FirstOrDefaultAsync(s => s.Id == id);
        if (existingStudent == null)
        {
            return NotFound(new
            {
                Message = "Student not found"
            });
        }

        _Context.students.Remove(existingStudent);
        await _Context.SaveChangesAsync();
        return Ok(new
        {
            Message = "Student deleted"
        });
    }

    [HttpGet("department/{department}")]
    public IActionResult GetDepartment(string department)
    {
        var student = _Context.students
            .Where(s => s.Department == department)
            .ToList();
        if (student.Count == 0)
        {
            return NotFound(
                new
                {
                    Message = "Department not found"
                }
                );
        }

        var studentdto = _mapper.Map<List<StudentReadDto>>(student);
        return Ok(studentdto);
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _Context.students
            .FirstOrDefaultAsync(s => s.Email == dto.Email && s.Password == dto.Password);

        if (user == null)
        {
            return NotFound(new
            {
                Message = "User not found"
            });
        }
        
        HttpContext.Session.SetString("email", user.Email);
        var studentDto = _mapper.Map<StudentReadDto>(user);
        return Ok(studentDto);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Ok(new
        {
            Message = "Logout successful"
        });
    }
    
}