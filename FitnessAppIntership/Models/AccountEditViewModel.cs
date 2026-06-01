using System.ComponentModel.DataAnnotations;

namespace FitnessAppIntership.Models
{
    public class AccountEditViewModel
    {
        public string Id { get; set; }
        [Required]
        public string Username { get; set; }
        public string? PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; }
    }
}
