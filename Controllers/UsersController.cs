using HaladoProgBeadando.Data;
using HaladoProgBeadando.Repositories;
using HaladoProgBeadando.Requests;
using Microsoft.AspNetCore.Mvc;

namespace HaladoProgBeadando.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(UserRepository userRepository) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] UserRegisterRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (await userRepository.EmailExistsAsync(request.Email)) return Conflict("Email already exists");
        var userEntity = new UserEntity
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password,
            Role = request.Role,
            IsLevelezos = request.IsLevelezos
        };
        await userRepository.CreateAsync(userEntity);
        return Ok();
    }

    [HttpGet("{userId:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(long userId)
    {
        var user = await userRepository.GetByIdAsync(userId);
        return user != null ? Ok(user) : NotFound();
    }

    [HttpPut("{userId:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long userId, [FromBody] UserUpdateRequest request)
    {
        var userEntity = await userRepository.GetByIdAsync(userId);
        if (userEntity == null) return NotFound();
        if (userEntity.IsActive == false) return Forbid("User is deactivated");
        if (request.Email != null)
        {
            if (await userRepository.EmailExistsForOtherUserAsync(request.Email, userEntity.Id)) return Conflict("Email already exists");
            userEntity.Email = request.Email;
        }
        if (request.Name != null) userEntity.Name = request.Name;
        if (request.Password != null) userEntity.Password = request.Password;

        await userRepository.UpdateAsync(userEntity);
        return Ok();
    }

    [HttpPost("{userId:long}/deactivate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(long userId)
    {
        var userEntity = await userRepository.GetByIdAsync(userId);
        if (userEntity == null) return NotFound();
        userEntity.IsActive = false;
        await userRepository.UpdateAsync(userEntity);
        return Ok();
    }

    [HttpPost("{userId:long}/reactivate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reactivate(long userId)
    {
        var userEntity = await userRepository.GetByIdAsync(userId);
        if (userEntity == null) return NotFound();
        userEntity.IsActive = true;
        await userRepository.UpdateAsync(userEntity);
        return Ok();
    }
}

