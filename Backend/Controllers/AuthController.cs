using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Job_Portal.DTOs;
using Job_Portal.Data;
using Job_Portal.Backend.Models;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{

    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ApplicationDbContext context , IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

     private string GenerateJwtToken(User user) {

        var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("FullName", user.FullName)
            };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken (
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7), // Token valid for 7 days
            signingCredentials: creds
            );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    [HttpPost("/register")]
    public  IActionResult Register([FromBody] RegisterDto registerdto){

        var existingUser =  _context.Users.FirstOrDefault(u => u.Email == registerdto.Email);

        if(existingUser != null) {
            return BadRequest("The Email is Already Registred");
        }

        var newUser = new User
        {
            FullName = registerdto.Name,
            Email = registerdto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerdto.Password),
            Role = registerdto.Role
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        return Ok(new
        {
            Message = "User Registered Successfully"
        });
    }

    [HttpPost("/login")]
    public  IActionResult Login([FromBody] LoginDto logindto) {

        var user =  _context.Users.FirstOrDefault(u => u.Email == logindto.Email);

        if(user == null || !BCrypt.Net.BCrypt.Verify(logindto.Password , user.PasswordHash)) {
            return BadRequest("Invalid Email or Password");
        }

        var token = GenerateJwtToken(user);

        return Ok(new {
            Message = "Logined Successfully",
            Token = token,
            Role = user.Role
        });
    }

    [HttpGet("/testJWT")]
    [Authorize]
    public IActionResult test() {
        return Ok("The JWT is Working");
    }

    [HttpGet("/testrole")]
    [Authorize(Roles = "Employer,Candidate")]
    public IActionResult testing() {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        return Ok($"Your role is {role}");
    }
    

}


