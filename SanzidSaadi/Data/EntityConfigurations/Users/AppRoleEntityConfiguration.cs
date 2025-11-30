using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanzidSaadi.Entities.Users;

namespace SanzidSaadi.Data.EntityConfigurations.Users
{
    public class AppRoleEntityConfiguration : IEntityTypeConfiguration<AppRole>
    {
        public void Configure(EntityTypeBuilder<AppRole> builder)
        {
            builder.ToTable("AppRoles");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .HasMaxLength(50);

            builder.Property(r => r.NormalizedName)
                .HasMaxLength(50);

            builder.Property(r => r.Description)
                .HasMaxLength(500);

            builder.HasMany(r => r.UserRoles)
                .WithOne(ur => ur.Role)
                .HasForeignKey(ur => ur.RoleId);
        }
    }
}
