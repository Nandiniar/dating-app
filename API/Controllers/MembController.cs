using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    // Asynchronous code
    public class MembController(AppDbContext context) : ControllerBase
    {

        [HttpGet]
        // with async it is essential to write await otherwise it will not work as 
        // asynchronous

        public async Task<ActionResult<IReadOnlyList<AppUsers>>> GetMembers()
        {
            var members = await context.Users.ToListAsync();
            return members;
        }

        [HttpGet("{id}")] // localhost/api/Members/bob-id   
        public async Task<ActionResult<AppUsers>> GetMember(string id)
        {
            var members = await context.Users.FindAsync(id); // it is used to find the user on the basis of the primary key
            if (members == null)
            {
                return NotFound();
            }
            return members;
        }

    }
}
