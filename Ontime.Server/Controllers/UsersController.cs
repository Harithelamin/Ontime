using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ontime.Server.DAL;

namespace Ontime.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IUserRepository _db;
        private ILogger<UsersController> _log;
        public UsersController(IConfiguration config, IUserRepository db, ILogger<UsersController> log)
        {
            _config = config;
            _db = db;
            _log = log;

        }
        [HttpGet]
        [AllowAnonymous]
        [Route("GetUsers")]
        public async Task<ActionResult> Users()
        {
            List<Users> users = await _db.get();
            return Ok(users); // returnerer alltid OK, null ved tom DB
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("GetUser/{id}")]
        public async Task<ActionResult> GetUser(string id)
        {
            try
            {
                var user = await _db.get(id);
                if (user == null)
                {
                    _log.LogInformation("The user could not found");
                    return NotFound("The user could not found");
                }
                return Ok(user);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error in input validation: '{ex}'");
                _log.LogInformation("Error in input validation");
                return BadRequest("Error on server");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("RegisterUser")]
        public async Task<ActionResult> RegisterUser([FromBody]Users user)
        {
          try
            {
                if (user != null)
                {
                    bool returOK = await _db.register(user);
                    if (!returOK)
                    {
                        _log.LogInformation("The user could not be saved!");
                        return BadRequest("The user could not be saved");
                    }
                    return Ok("The user was saved");
                }
                _log.LogInformation("Error in input validation");
                return BadRequest("Error on server");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in input validation: '{ex}'");
                _log.LogInformation("Error in input validation");
                return BadRequest("Error on server");
            }
        }

        [HttpPut]
        [AllowAnonymous]
        [Route("UpdateUser")]
        public IActionResult? UpdateUser(string id)
        {
            try
            {
                var foundUser = _db.get(id);
                if (foundUser != null)
                {
                    return Ok(foundUser);
                }
                return Ok("User Updated successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in input validation: '{ex}'");
                _log.LogInformation("Error in input validation");
                return BadRequest("Error on server");
            }
        }       
    }
}
