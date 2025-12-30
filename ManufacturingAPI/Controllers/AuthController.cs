using System;
using Manufacturing.Data.Data;
using Manufacturing.Data.Models;
using Microsoft.AspNetCore.Mvc;


namespace ManufacturingAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly ManufacturingContext _context;

        public AuthController(ITokenService tokenService, ManufacturingContext context)
        {
            _tokenService = tokenService;
            _context = context;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var user = _context.Users.SingleOrDefault(u => u.Username == login.Username);

            if (user == null || !VerifyPassword(login.Password, user.PasswordHash))
                return Unauthorized("Invalid username or password");

            var token = _tokenService.GenerateToken(user);
            return Ok(new { Token = token });
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            // In a real app, use a secure hash function (e.g., bcrypt or PBKDF2)
            return inputPassword == storedHash;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterModel registerModel)
        {
            if (_context.Users.Any(u => u.Username == registerModel.Username))
                return BadRequest("Username already exists");

            // Create the new user
            var user = new User
            {
                Username = registerModel.Username,
                PasswordHash = registerModel.Password // Note: Never store passwords in plain text! Hash them.
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("User registered successfully");
        }

        [HttpGet("checkuser")]
        public IActionResult CheckUser(string username)
        {
            var userExists = _context.Users.Any(u => u.Username == username);
            return Ok(userExists);
        }
    }

}
