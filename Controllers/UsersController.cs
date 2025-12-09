using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repo;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserRepository repo, ILogger<UsersController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    // GET: api/users
    [HttpGet]
    public async System.Threading.Tasks.Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        try
        {
            // return a snapshot to avoid enumerating concurrent collection multiple times
            var users = (await _repo.GetAllAsync()).ToList();
            return Ok(users);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            return StatusCode(500, "An error occurred while retrieving users.");
        }
    }

    // GET: api/users/{id}
    [HttpGet("{id:guid}")]
    public async System.Threading.Tasks.Task<ActionResult<User>> GetById(System.Guid id)
    {
        try
        {
            var user = await _repo.GetByIdAsync(id);
            if (user is null)
            {
                return NotFound(new { Message = "User not found" });
            }

            return Ok(user);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", id);
            return StatusCode(500, "An error occurred while retrieving the user.");
        }
    }

    // POST: api/users
    [HttpPost]
    public async System.Threading.Tasks.Task<ActionResult<User>> Create([FromBody] CreateUserDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var user = new User
            {
                Id = System.Guid.NewGuid(),
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = dto.Email.Trim()
            };

            await _repo.CreateAsync(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, "An error occurred while creating the user.");
        }
    }

    // PUT: api/users/{id}
    [HttpPut("{id:guid}")]
    public async System.Threading.Tasks.Task<IActionResult> Update(System.Guid id, [FromBody] UpdateUserDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound(new { Message = "User not found" });

            var updated = existing with
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = dto.Email.Trim()
            };

            var ok = await _repo.UpdateAsync(updated);
            return ok ? NoContent() : NotFound(new { Message = "User not found" });
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return StatusCode(500, "An error occurred while updating the user.");
        }
    }

    // DELETE: api/users/{id}
    [HttpDelete("{id:guid}")]
    public async System.Threading.Tasks.Task<IActionResult> Delete(System.Guid id)
    {
        try
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { Message = "User not found" });
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", id);
            return StatusCode(500, "An error occurred while deleting the user.");
        }
    }
}
