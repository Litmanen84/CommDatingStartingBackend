using CommDating.API.DTOs;
using CommDating.API.Mappers;
using CommDating.API.Services;
using CommDating.BLL.Services.Interfaces;
using CommDating.DATA.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommDating.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserRepository _userRepository;
        private readonly AuthService _authService;

        public AuthController(IUserService userService, IUserRepository userRepository, AuthService authService)
        {
            _userService = userService;
            _userRepository = userRepository;
            _authService = authService;
        }

        [HttpPost("register", Name = "Register user")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterFormDTO dto)
        {
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var user = AuthMappers.ToEntity(dto);
                    var created = await _userService.RegisterAsync(user);
                    return Created();
                }
                catch (Exception ex)
                {
                    // Se l'eccezione contiene un messaggio specifico di validazione (username/email)
                    return BadRequest(ex.Message);
                }
            }
        }

        [HttpPost("login", Name = "Login user")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginFormDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var user = await _userService.Login(dto.Username, dto.Password);
                if (user == null)
                {
                    return Unauthorized("Invalid username or password.");
                }
                string token = _authService.GenerateToken(user);
                return Ok(new TokenResponse { Token = token });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while logging in. Error: {ex}");
            }
        }
    }
}
