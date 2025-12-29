using Ontime.Server.DAL;
using Ontime.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ontime.Server.Controllers
{
    public class AccountController : Controller
    {
        private readonly SystemContekst _db;
        public AccountController(SystemContekst db)
        {
            _db = db;

        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel userdata)
        {

            if (userdata != null)
            {
                //Checks if the user has been saved before.
                var alreadySavedData = _db.Users.Where(Uid => Uid.Id == userdata.UserId).FirstOrDefault();



                if (ModelState.IsValid)
                {

                    //create a JWT token using Asp.Net Core's JWT Authentication.
                    var claims = new[]
                  {
                        new Claim(JwtRegisteredClaimNames.Sub, userdata.FirstName),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        new Claim(JwtRegisteredClaimNames.UniqueName, userdata.UserId )
                    };

                    var loginKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("MySuperSecureKey"));

                    var token = new JwtSecurityToken(
                        issuer: "ifeoluwa",
                        audience: "ifeoluwa",
                        expires: DateTime.UtcNow.AddYears(1),
                        claims: claims,
                        signingCredentials: new SigningCredentials(loginKey, SecurityAlgorithms.HmacSha256)
                        );

                    if (alreadySavedData != null)
                    {
                        //Return user details alongside token.
                        return Ok(new
                        {
                            id = alreadySavedData.Id,
                            message = "User data has already been saved",
                            token = new JwtSecurityTokenHandler().WriteToken(token),
                            expiration = token.ValidTo,
                            username = alreadySavedData.UserName,
                            //pictureUrl = alreadySavedData.PictureUrl,
                            userRole = "user",
                        });
                    }

                    //Creates new user record in DB.
                    var user = new UserData
                    {
                        UserId = userdata.UserId,
                        FirstName = userdata.FirstName,
                        LastName = userdata.LastName,
                        PictureUrl = userdata.PictureUrl,
                        EmailAddress = userdata.EmailAddress,
                        Provider = userdata.Provider
                    };



                    await _db.AddAsync(user);

                    await _db.SaveChangesAsync();


                    //Return user details alongside token.
                    return Ok(new
                    {
                        id = user.Id,
                        message = "User Login successful",
                        username = user.FirstName,
                        pictureUrl = user.PictureUrl,
                        userRole = "user",
                        token = new JwtSecurityTokenHandler().WriteToken(token),
                        expiration = token.ValidTo
                    });

                }
            }

            var errors = ModelState.Values.First().Errors;

            return BadRequest(new JsonResult(errors));
        }    
    }
}
