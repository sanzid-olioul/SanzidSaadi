using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanzidSaadi.Entities.Users;

namespace SanzidSaadi.Data.EntityConfigurations.Users
{
    public class AppUserRoleEntityConfiguration : IEntityTypeConfiguration<AppUserRole>
    {
        public void Configure(EntityTypeBuilder<AppUserRole> builder)
        {
            builder.ToTable("AppUserRoles");

            builder.HasKey(ur => new { ur.UserId, ur.RoleId });
        }
    }
}
