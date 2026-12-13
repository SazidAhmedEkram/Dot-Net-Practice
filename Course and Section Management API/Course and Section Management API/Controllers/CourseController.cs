using AutoMapper;
using Course_and_Section_Management_API.DTO;
using Course_and_Section_Management_API.EF;
using Course_and_Section_Management_API.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Guard;

namespace Course_and_Section_Management_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CourseController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CourseController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }


    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var course = await _context.Courses.ToListAsync();
        var courseDto = _mapper.Map<List<CourseReadDto>>(course);
        return Ok(courseDto);
    }
    
    // Get a course with its sec
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCourseBySection(Guid id)
    {
        var course = await _context.Courses
            .Include(s => s.Sections)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }
        
        var courseDto = _mapper.Map<CourseSectionDto>(course);
        return Ok(courseDto);
    }
    
    // Allow course filtering with type and semesterId. Add pageNumber and pageSize pagination and include the total
    // matching item count in the response.
    [HttpGet]
    public async Task<IActionResult> Get(
        String? Type,
        String? SemsesterId,
        int pageNumber = 1,
        int pageSize = 10
    )
    {
        var courses = _context.Courses.AsQueryable();
        
        // Filter

        if (Type != null)
        {
            courses = courses.Where(c => c.Type == Type);
        }

        if (SemsesterId != null)
        {
            courses = courses.Where(c => c.SemesterId == SemsesterId);
        }
        //Count
        int toatalCount = await courses.CountAsync();
        //courses = await courses.CountAsync(courses);
        // Pagination
        courses = courses
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
        
        var courseDto = _mapper.Map<List<CourseReadDto>>(courses);
        return Ok(courseDto);
    }
    
    
    // Create
    [SessionAuthorizer]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CourseCreateDto courseCreateDto)
    {
        var courseDto = _mapper.Map<Course>(courseCreateDto);
        await _context.Courses.AddAsync(courseDto);
        await _context.SaveChangesAsync();
        var courseReadDto = _mapper.Map<CourseReadDto>(courseDto);

        return Ok(courseReadDto);
    }

    
    // Update
    [HttpPut("{id}")]
    [SessionAuthorizer]
    public async Task<IActionResult> Update(Guid id, [FromBody] CourseUpdateDto courseUpdateDto)
    {
        var exits = _context.Courses.FirstOrDefault(
            c => c.Id == id
        );
        if (exits == null)
        {
            return NotFound(new { message = "Course not found" });
        }

        _mapper.Map(courseUpdateDto, exits);
        await _context.SaveChangesAsync();
        
        var dto = _mapper.Map<CourseReadDto>(exits);

        return Ok(dto);
    }
    
    // Delete 
    [HttpDelete("{id}")]
    [SessionAuthorizer]
    public async Task<IActionResult> Delete(Guid id)
    {
        var exist = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id
        );
        
        if (exist == null)
        {
            return NotFound(new{mesage = "Course not found"});
        }

        foreach (var course in _context.Courses)
        {
            if (course.Id == id)
            {
                _context.Courses.Remove(course);
            }
        }
        return Ok(exist);
    }
    
    

    [HttpPost("admin/login")]
    public async Task<IActionResult> login([FromBody] AdminLogin adminLogin)
    {
        if (adminLogin.Email == "admin@gmail.com" && adminLogin.Password == "admin")
        {
            HttpContext.Session.SetString("email", adminLogin.Email);
            return Ok();
        }
        return BadRequest();
    }

    [HttpGet("admin/logout")]
    public IActionResult logout()
    {
        HttpContext.Session.Remove("email");
        return Ok();
    }
    
    
}