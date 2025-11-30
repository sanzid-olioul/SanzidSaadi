using System.ComponentModel.DataAnnotations;

namespace SanzidSaadi.Models
{
    public class ExternalLoginModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
    }
}
