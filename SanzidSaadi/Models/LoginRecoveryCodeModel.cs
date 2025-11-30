using System.ComponentModel.DataAnnotations;

namespace SanzidSaadi.Models
{
    public class LoginRecoveryCodeModel
    {
        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "Recovery Code")]
        public string RecoveryCode { get; set; } = "";
    }
}
