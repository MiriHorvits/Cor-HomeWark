using _2026_10_06.Models;
using _2026_10_06.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _2026_10_06.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = CoreRoles.Admin)]
public sealed class UsersController(IUserCore userCore) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<CoreUserDto>> GetAll() => Ok(userCore.GetAll().Select(ToDto));

    [HttpGet("{id:int}")]
    public ActionResult<CoreUserDto> GetById(int id)
    {
        var user = userCore.GetById(id);
        return user is null ? NotFound() : Ok(ToDto(user));
    }

    [HttpPost]
    public ActionResult<CoreUserDto> Create([FromBody] CreateUserRequest request)
    {
        try { return Ok(ToDto(userCore.Create(request))); }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
        catch (InvalidOperationException exception) { return Conflict(exception.Message); }
    }

    [HttpPut("{id:int}")]
    public ActionResult<CoreUserDto> Update(int id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            var user = userCore.Update(id, request);
            return user is null ? NotFound() : Ok(ToDto(user));
        }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
        catch (InvalidOperationException exception) { return Conflict(exception.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => userCore.Delete(id) ? NoContent() : NotFound();

    private static CoreUserDto ToDto(CoreUser user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        DisplayName = user.DisplayName,
        Role = user.Role,
        IsActive = user.IsActive
    };
}
