using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SanzidSaadi.Data.EntityConfigurations.Users;
using SanzidSaadi.Entities.Users;

namespace SanzidSaadi.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid,
        IdentityUserClaim<Guid>, AppUserRole, IdentityUserLogin<Guid>,
        IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfiguration(new AppRoleEntityConfiguration());
            builder.ApplyConfiguration(new AppUserEntityConfiguration());
            builder.ApplyConfiguration(new AppUserRoleEntityConfiguration());
            builder.ApplyConfiguration(new UserProfileEntityConfiguration());
        }

        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    }
}
