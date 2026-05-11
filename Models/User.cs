using System.ComponentModel.DataAnnotations;

namespace PlantCare.Models
{
    public class User
    {
        [Key] // Primary Key
        public int UserId { get; set; }

        [Required] // ما بيقبل null
        public string UserName { get; set; }

        [Required]
        [EmailAddress] // تحقق من الايميل
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Phone { get; set; }

        public DateTime Created_at { get; set; } = DateTime.Now;

        public string Role { get; set; } = "User";
        // Navigation Properties
        public ICollection<UserPlant> UserPlants { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Notification> Notifications { get; set; }


    }
}
