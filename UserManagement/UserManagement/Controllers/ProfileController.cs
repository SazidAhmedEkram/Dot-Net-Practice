using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.DTOs;
using UserManagement.Models;

namespace UserManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    
    public ProfileController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        var profile = await _context.Profiles
            .FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
        {
            return NotFound(new
            {
                Message = "Profile not found"
            });
        }

        var profileDto = _mapper.Map<ProfileDto>(profile);
        return Ok(profileDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProfile(ProfileCreateDto profileDto)
    {   
        // Check wheather the user exists
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == profileDto.UserId);

        if (user == null)
        {
            return NotFound(new { Message = "User not found" });
        }
        
        
        // Check wheather the user already has a profile
        var existingProfile = await _context.Profiles
            .FirstOrDefaultAsync(p => p.UserId == profileDto.UserId);

        if (existingProfile != null)
        {
            return Conflict(new {Message = "Profile already exists"});
        }
        
        var profile = _mapper.Map<UserProfile>(profileDto);
        
        // Save Profile
        await _context.Profiles.AddAsync(profile);
        await _context.SaveChangesAsync();
        return Created();
    }
}