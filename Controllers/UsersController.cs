using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechHiveUserAPI.Data;
using TechHiveUserAPI.Models;

namespace TechHiveUserAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserDbContext _context;

        public UsersController(UserDbContext context)
        {
            _context = context;
        }

        [HttpPost]
[HttpPost]
public async Task<ActionResult<User>> CreateUser(User user)
{
   if (!ModelState.IsValid)
{
    var errors = ModelState
        .Where(e => e.Value != null && e.Value.Errors.Count > 0)
        .Select(e => new {
            Field = e.Key,
            Messages = e.Value!.Errors.Select(err => err.ErrorMessage)
        });

    return BadRequest(new {
        error = "Validation failed.",
        details = errors,
        timestamp = DateTime.UtcNow
    });
}


    var existingUser = await _context.Users
        .FirstOrDefaultAsync(u =>
            u.Email == user.Email &&
            u.Name == user.Name &&
            u.Department == user.Department);

    if (existingUser != null)
{
    return Conflict(new {
        error = "User already exists.",
        timestamp = DateTime.UtcNow
    });
}


    _context.Users.Add(user);
    await _context.SaveChangesAsync();
    return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
}


       [HttpGet("{id}")]
public async Task<ActionResult<User>> GetUser(int id)
{
    var user = await _context.Users.FindAsync(id);
    if (user == null)
    {
        return NotFound(new {
            error = $"User with ID {id} was not found.",
            path = HttpContext.Request.Path,
            timestamp = DateTime.UtcNow
        });
    }
    return Ok(user);
}




        [HttpPut("{id}")]
public async Task<IActionResult> UpdateUser(int id, User updatedUser)
{
    if (id != updatedUser.Id) return BadRequest();

    if (!ModelState.IsValid)
{
    var errors = ModelState
        .Where(e => e.Value != null && e.Value.Errors.Count > 0)
        .Select(e => new {
            Field = e.Key,
            Messages = e.Value!.Errors.Select(err => err.ErrorMessage)
        });

    if (id != updatedUser.Id)
{
    return BadRequest(new {
        error = "ID in URL does not match ID in body.",
        timestamp = DateTime.UtcNow
    });
}

}


    _context.Entry(updatedUser).State = EntityState.Modified;
    await _context.SaveChangesAsync();
    return NoContent();
}


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }
    }
}
