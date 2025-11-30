using System.ComponentModel.DataAnnotations;

namespace SanzidSaadi.Models
{
    public class ForgetPasswordModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
    }
}
