using Microsoft.AspNetCore.Identity;

namespace SanzidSaadi.Entities.Users
{
    public class AppUserRole : IdentityUserRole<Guid>
    {
        public AppUser? User { get; set; }
        public AppRole? Role { get; set; }
    }
}
