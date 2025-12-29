using System.ComponentModel.DataAnnotations;

namespace Ontime.Server.Models
{
    public class UserData
    {
        [Key]
        public int Id { get; set; }
        public required string UserId { get; set; }

        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public required string EmailAddress { get; set; }

        public required string PictureUrl { get; set; }

        public required string Provider { get; set; }

        public string Fullname()
        {
            return FirstName + " " + LastName;
        }
    }
}
