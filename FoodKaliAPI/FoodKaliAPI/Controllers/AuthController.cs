using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FoodKaliAPI.Models;
using FoodKaliAPI.Data;
using FoodKaliAPI.DTOs;

namespace FoodKaliAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly FoodKaliDbContext _context;
        public AuthController(FoodKaliDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDTO Model)
        {
            var user = new User
            {
                Name = Model.Name,
                Email = Model.Email,
                PasswordHash = Model.Password,
                Phone = Model.Phone,
                Address = Model.Address,
                RoleId = Model.RoleId,
                CreatedAt = DateTime.Now,
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "User Registered Successfully" });
        }
    }
}
