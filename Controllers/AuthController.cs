using Microsoft.AspNetCore.Mvc;
using final_dart.Commands.Auth;
using final_dart.Models.DTOs;
using System.Threading.Tasks;

namespace final_dart.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly RegisterCommand _registerCommand;
        private readonly LoginCommand _loginCommand;

        public AuthController(RegisterCommand registerCommand, LoginCommand loginCommand)
        {
            _registerCommand = registerCommand;
            _loginCommand = loginCommand;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            var result = await _registerCommand.ExecuteAsync(dto);
            if (result != "Registration successful!")
            {
                return BadRequest(new { message = result });
            }
            return Ok(new { message = result });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest dto)
        {
            var result = await _loginCommand.ExecuteAsync(dto);
            if (result.StartsWith("Invalid"))
            {
                return Unauthorized(new { message = result });
            }
            return Ok(new { message = result });
        }
    }
}