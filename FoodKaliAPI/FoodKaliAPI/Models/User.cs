using System;
using System.ComponentModel.DataAnnotations;

namespace FoodKaliAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public int RoleId { get; set; }

        public DateTime CreatedAt { get; set; }

        public Role Role { get; set; }
    }
}