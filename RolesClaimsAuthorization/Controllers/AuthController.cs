using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PolicyAuthorizationApi.Enums;
using PolicyAuthorizationApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PolicyAuthorizationApi.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private static readonly List<User> Users =
        [
            new()
            {
                UserName = "admin",
                Password = "password",
                UserRole = UserRoles.Admin,
                CanViewPolicy = true
            },
            new()
            {
                UserName = "underwriter1",
                Password = "password",
                UserRole = UserRoles.Underwriter,
                CanViewPolicy = true
            },
            new()
            {
                UserName = "underwriter2",
                Password = "password",
                UserRole = UserRoles.Underwriter,
                CanViewPolicy = false
            },
            new()
            {
                UserName = "user",
                Password = "password",
                UserRole = UserRoles.User,
                CanViewPolicy = false
            }
        ];
        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpPost("login")]
        public IActionResult Login(LoginRequestDto request)
        {            
            var user = Users.FirstOrDefault(u =>
                u.UserName == request.UserName && u.Password == request.Password);

            if (user == null)
                return Unauthorized("Invalid username or password");

            var role = user.UserRole.ToString();

            var canViewPolicy = user.CanViewPolicy.ToString().ToLower();

            var jwtSetting = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSetting["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.UserName),
                new Claim(ClaimTypes.Role,role),
                new Claim("CanViewPolicy", canViewPolicy)
            };
            var token = new JwtSecurityToken(
                issuer: jwtSetting["Issuer"],
                audience: jwtSetting["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new 
            {   
                Token = tokenString,
                Role = role,
                CanViewPolicy = canViewPolicy
            });
        }
    }
}
