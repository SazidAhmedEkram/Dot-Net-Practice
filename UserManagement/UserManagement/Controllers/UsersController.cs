using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.DTOs;
using UserManagement.Guard;
using UserManagement.Models;

namespace UserManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper; // IMapper is a auto mapper interface

    public UsersController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    [SessionAuthorizer]
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users.ToListAsync();
        
        // Manual Mapping
        var userDtos = users.Select(user => new UserReadDTO
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Department = user.Department,
            CreditCompleted = user.CreditCompleted
        }).ToList();
        return Ok(userDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => id == u.Id);
        if (user == null)
        {
            return NotFound();
        }
        // Auto Mapper
        var userDto = _mapper.Map<UserReadDTO>(user);
        
        return Ok(userDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(UserCreateDto dto)
    {
        
        
        // Manual Mapping
       /*
        var user = new User();
        user.Name = dto.Name;
        user.Email = dto.Email;
        user.Password = dto.Password;
        user.Department = dto.Department;
        user.CreditCompleted = dto.CreditCompleted;*/

       var user = _mapper.Map<User>(dto);
        
        
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var userDto = _mapper.Map<UserReadDTO>(user);
        return Ok(userDto);
    }

    [HttpGet("department/{department}")]
    public async Task<IActionResult> GetUsersByDepartment(string department)
    {
        var users = await _context.Users
            .Where(u => u.Department == department)
            .ToListAsync();
        var userDtos = _mapper.Map<List<UserReadDTO>>(users);
        return Ok(userDtos);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(Guid id, UserUpdateDto dto)
    {
        var existingUser  = await _context.Users.FirstOrDefaultAsync(u => id == u.Id);
        if (existingUser == null)
        {
            return NotFound();
        }
        
   /*     existingUser.Name = dto.Name;
        existingUser.Email = dto.Email;
        existingUser.Department = dto.Department;
        existingUser.CreditCompleted = dto.CreditCompleted;
        existingUser.Password = dto.Password; */
   
        // Auto Mapping
        
        // AutoMapper: Update existing user
        _mapper.Map(dto, existingUser);

        // Save changes
        await _context.SaveChangesAsync();

        // Map entity to Read DTO
        var userDto = _mapper.Map<UserReadDTO>(existingUser);

        return Ok(userDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => id == u.Id);
        if (existingUser == null)
        {
            return NotFound();
        }

        _context.Users.Remove(existingUser);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("login")]
    public async Task<IActionResult> userLogin(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(
            u => u.Email == dto.Email && u.Password  == dto.Password
            );

        if (user == null)
        {
            return Unauthorized(
                 new
                 {
                     Message = "Please enter a valid email address and password"
                 }
            );
        }
        // Store the user's email in the session
        HttpContext.Session.SetString("email", user.Email);
        return Ok(
            new
            {
                message = "Successfully logged in",
                user = _mapper.Map<UserReadDTO>(user)
            }
            );

    }

    [HttpPost("logout")]
    public IActionResult logout()
    {
        HttpContext.Session.Clear();
        return Ok(
            new { message = "Successfully logged out" }
            );
    }
}