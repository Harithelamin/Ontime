using System.ComponentModel.DataAnnotations.Schema;

namespace Ontime.Server.Models
{
    public class UserModel
    {
        public  string? userName { get; set; }
        public  string? FullName { get; set; }
        public string? phoneNumber { get; set; }
        public string? Email { get; set; } 
        public DateTime DateOfBirth { get; set; }
        [NotMapped]
        public string? StringDateOfBirth { get; set; }
        public string? Password { get; set; }

        public string? Role { get; set; }
    }
}
