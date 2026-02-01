using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserDirectoryAPI.Model;


namespace UserDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserDirectoryController : ControllerBase
    {
        private readonly AppDbContext db;
        public UserDirectoryController(AppDbContext context)
        {
            db = context;
        }


        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<UserDirectoryModel>>> Users()
        {
            return await db.UserDirectoryModels.ToListAsync();
        }

        [HttpGet("user/{id}")]
        public async Task<ActionResult<UserDirectoryModel>> User(int id)
        {
            var user = await db.UserDirectoryModels.FindAsync(id);
            if (user != null)
            {
                return user;
            }
            return NotFound();
        }

        [HttpPost("createuser")]
        public async Task<ActionResult<UserDirectoryModel>> CreateUser(UserDirectoryModel model)
        {
            db.UserDirectoryModels.Add(model);
            await db.SaveChangesAsync();
            return CreatedAtAction("User", new { Id = model.Id }, model);
        }

        [HttpPut("user/{id}")]
        public async Task<IActionResult> EditUser(int id, UserDirectoryModel model)
        {
            model.Id = id;

            db.Entry(model).State = EntityState.Modified;
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }

            }
            return Ok(model);
        }

        [HttpDelete("user/{id}")]
        public async Task<ActionResult<UserDirectoryModel>> DeleteUser(int Id)
        {
            var user = await db.UserDirectoryModels.FindAsync(Id);
            if (user == null)
            {
                return NotFound();
            }
            db.UserDirectoryModels.Remove(user);
            await db.SaveChangesAsync();

            return user;
        }


        private bool UserExists(int Id)
        {
            return db.UserDirectoryModels.Any(v => v.Id == Id);
        }
    }
}
