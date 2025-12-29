
using Microsoft.AspNetCore.Identity;

namespace Ontime.Server.Models
{
    public class User : IdentityUser
    {
        //[Key]
        //public int Id { get; set; }
        //[Required]
        //public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }

        //public string? Passord { get; set; }
        public byte[]? Salt { get; set; }
    }
}
