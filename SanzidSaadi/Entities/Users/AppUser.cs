using Microsoft.AspNetCore.Identity;
using SanzidSaadi.Enums;

namespace SanzidSaadi.Entities.Users
{
    public class AppUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public Gender Gender { get; set; }
        public Guid ProfileId { get; set; }
        public UserProfile? Profile { get; set; }
        public ICollection<AppUserRole>? UserRoles { get; set; }
    }
}
