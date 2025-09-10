using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static Dictionary<int, User> _users = new()
        {
            { 1, new User { Id = 1, FirstName = "Alice", LastName = "Johansson", Email = "alice.j@techhive.com", Department = "HR" } },
            { 2, new User { Id = 2, FirstName = "Björn", LastName = "Lindberg", Email = "bjorn.l@techhive.com", Department = "IT" } }
        };

        private static int _nextId = 3;

        // GET: api/users
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var users = _users.Values.Skip((page - 1) * pageSize).Take(pageSize);

            return Ok(users);
        }

        // the try-catch block is not needed anymore since errorhandeling middlware was added
        // GET: api/users/{id}
        //[HttpGet("{id}")]
        //public ActionResult<User> GetUserById(int id)
        //{
        //    try
        //    {
        //        if (!_users.TryGetValue(id, out var user))
        //        {
        //            return NotFound(new
        //            {
        //                Message = $"User with ID {id} was not found.",
        //                Timestamp = DateTime.UtcNow
        //            });
        //        }
        //        return Ok(user);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            Message = "An unexpected error occurred while retrieving the user.",
        //            Details = ex.Message,
        //            Timestamp = DateTime.UtcNow
        //        });
        //    }
        //}
        [HttpGet("{id}")]
        public ActionResult<User> GetUserById(int id)
        {
            if (!_users.TryGetValue(id, out var user))
            {
                return NotFound(new
                {
                    Message = $"User with ID {id} was not found.",
                    Timestamp = DateTime.UtcNow
                });
            }

            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User newUser)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            newUser.Id = _nextId++;
            _users[newUser.Id] = newUser;
            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_users.ContainsKey(id))
                return NotFound();

            updatedUser.Id = id;
            _users[id] = updatedUser;
            return NoContent();
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            if (!_users.Remove(id))
                return NotFound();

            return NoContent();
        }
        
        [HttpGet("throw")]
        public IActionResult CrashTest()
        {
            throw new InvalidOperationException("Simulated failure");
        }
    }
}
