using JwtAuth.Entities;
using JwtAuth.Dto;
using Microsoft.AspNetCore.Mvc;
using JwtAuth.Services;
using Microsoft.AspNetCore.Authorization;

namespace JwtAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<User?>> Register(UserDto request)
        {
            var user = await _service.RegisterAsync(request);

            if (user == null)
            {
                return BadRequest("User already exists.");
            }

            return Ok(user);
        }


        [HttpPost("Login")]
        public async Task<ActionResult<TokenResponseDto?>> Login(UserDto request)
        {
            var token = await _service.LoginAsync(request);

            if (token == null)
            {
                return BadRequest("Invalid username or password.");
            }

            return Ok(token);
        }
        [HttpPost("Login")]
        public async Task<ActionResult<TokenResponseDto?>> Login(UserDto request)
        {
            var token = await _service.LoginAsync(request);

            if (token == null)
            {
                return BadRequest("Invalid username or password.");
            }

            return Ok(token);
        }



        [HttpGet("Auth")]
        [Authorize]
        public ActionResult<string> Auth()
        {
            return Ok();
        }

        [HttpGet("Admin")]
        [Authorize]
        public ActionResult<string> AdminRoles()
        {
            return Ok();
        }
    }
}
