using Microsoft.AspNetCore.Identity;

namespace SanzidSaadi.Entities.Users
{
    public class AppRole : IdentityRole<Guid>
    {
        public string? Description { get; set; }
        public ICollection<AppUserRole>? UserRoles { get; set; }
    }
}
