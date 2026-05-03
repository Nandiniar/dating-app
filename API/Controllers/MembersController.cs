using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    // This is the synchronous code
    [Route("api/[controller]")]
    [ApiController] // Apicontroller se sab khud he automatically ho jata hai  like validation
    // error handling , data binding etc sab khud se hote hai
    public class MembersController(AppDbContext context) : ControllerBase // ControllerBase means api not ui
    // controller me api and ui dono hote hai
    // Controllerbase means ke jab api call hoge toh data return hoga html page nhi
    {
        [HttpGet] // localhost/api/Members
        public ActionResult<IReadOnlyList<AppUsers>> GetMembers()
        //ActionResult response bhejne ke liye use hota hai like ke ok response, error
        // IReadOnlyList this is use ke hum bas list ko read kar sakye hai but change nhi
        {

            var members = context.Users.ToList();
            return members;
        }

        [HttpGet("{id}")] // localhost/api/Members/bob-id   
        public ActionResult<AppUsers> GetMember(string id)
        {
            var members = context.Users.Find(id); // it is used to find the user on the basis of the primary key
            if (members == null)
            {
                return NotFound();
            }
            return members;
        }

    }
}
