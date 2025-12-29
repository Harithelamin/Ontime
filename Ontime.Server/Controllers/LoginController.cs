using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Ontime.Server.DAL;
using Ontime.Server.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ontime.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class LoginController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IUserRepository _db;
        public LoginController(IConfiguration config, IUserRepository db)
        {
            _config = config;
            _db = db;
        }
        // user details are hardcoded for simplicity. Ideally it should be stored in a database.
        private List<User> appUsers = new List<User>
        {
            new User {  FullName = "Admin",  UserName = "admin", Password = "1234", Role = "Admin" },
            new User {  FullName = "Ankit",  UserName = "ankit", Password = "1234", Role = "User" }
        };


        [HttpPost]
        [AllowAnonymous]
        public  async Task<IActionResult> Login([FromBody] Users login)
        {
            IActionResult response = Unauthorized();

            Users user =await AuthenticateUser(login);
            if (user != null)
            {
                var tokenString = GenerateJWT(user);
                response = Ok(new
                {
                    token = tokenString,
                    userDetails = user,
                });
            }

            return response;
        }

        async Task<Users> AuthenticateUser(Users loginCredentials)
        {
            //Users user = appUsers.SingleOrDefault(x => x.UserName == loginCredentials.UserName && x.Password == loginCredentials.pass);
            Users user = await _db.uthorized(loginCredentials);
            return user;
        }

        string GenerateJWT(Users userInfo)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userInfo.UserName),
                new Claim("fullName", userInfo.FullName.ToString()),
                new Claim("role",userInfo.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
