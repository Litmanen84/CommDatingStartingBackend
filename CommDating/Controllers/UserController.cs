using CommDating.API.DTOs;
using CommDating.API.Exceptions;
using CommDating.API.Mappers;
using CommDating.BLL.Services.Interfaces;
using CommDating.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using CommDating.DATA.Repositories.Interfaces;

namespace CommDating.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserRepository _userRepository;

        public UserController(IUserService userService, IUserRepository userRepository)
        {
            _userService = userService;
            _userRepository = userRepository;
        }

        [HttpPost(Name = "Create user")]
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
                    return StatusCode(500, $"An error occurred while creating the user. Error: {ex}");
                }
            }
        }

        //    [HttpGet(Name = "Get all")]
        //    [ProducesResponseType(StatusCodes.Status200OK)]
        //    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //    public async Task<IActionResult> GetAll()
        //    {
        //        try
        //        {
        //            IEnumerable<User> users = await _userService.GetAllAsync();
        //            if (users == null || !users.Any())
        //            {
        //                return NotFound("No users found.");
        //            }

        //            List<GetAllDTO> usersDto = new List<GetAllDTO>();

        //            foreach (var user in users)
        //            {
        //                GetAllDTO dto = UserAPIMappers.GetAllToDTO(user);
        //                usersDto.Add(dto);
        //            }
        //            if (usersDto.Count == 0)
        //            {
        //                return NotFound("No users found.");
        //            }
        //            return Ok(usersDto);
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred while retrieving users. Error: {ex.Message}");
        //        }
        //    }

        [HttpGet("{id:int}", Name = "Get by id")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            User? user = await _userService.GetByIdAsync(id);
            if (user != null)
            {
                return Ok(user);
            }
            else
            {
                return NotFound($"User with ID {id} not found.");
            }
        }

        //    

        //    [HttpDelete("{id:int}", Name = "Delete user")]
        //    [ProducesResponseType(StatusCodes.Status204NoContent)]
        //    [ProducesResponseType(StatusCodes.Status404NotFound)]
        //    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //    public async Task<IActionResult> Delete(int id)
        //    {
        //        try
        //        {
        //            bool deleted = await _userService.DeleteAsync(id);
        //            if (deleted)
        //            {
        //                return NoContent(); // 204 No Content
        //            }
        //            else
        //            {
        //                return NotFound($"User with ID {id} not found.");
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred while deleting the user. Error: {ex}");
        //        }
        //    }

        //    [HttpPut(Name = "Update user")]
        //    [ProducesResponseType(StatusCodes.Status200OK)]
        //    [ProducesResponseType(StatusCodes.Status404NotFound)]
        //    [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //    public async Task<IActionResult> Update([FromBody] UpdateFormDTO user)
        //    {
        //        if (user == null)
        //        {
        //            return BadRequest("User data is required for update.");
        //        }
        //        try
        //            {
        //                User? targetUser = await _userService.GetByIdAsync(user.Id);
        //                if (targetUser == null)
        //                {
        //                    return NotFound($"User with ID {user.Id} not found.");
        //                }

        //            await _userService.UpdateAsync(user);

        //            return Ok(user);
        //            }
        //        catch (NotFoundException)
        //        {
        //            return NotFound($"User with ID {user.Id} not found.");
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred while updating the user. Error: {ex}");
        //        }
        //    }
    }
}
