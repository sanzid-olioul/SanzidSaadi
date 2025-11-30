using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SanzidSaadi.Entities.Users;

namespace SanzidSaadi.Data.EntityConfigurations.Users
{
    public class UserProfileEntityConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfiles");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .ValueGeneratedNever();

            builder.Property(p => p.ProfileImageUrl)
                .HasMaxLength(250);

            builder.Property(p => p.Bio)
                .HasMaxLength(500);

            builder.Property(p => p.Address)
                .HasMaxLength(250);

            builder.Property(p => p.City)
                .HasMaxLength(100);

            builder.Property(p => p.Country)
                .HasMaxLength(100);
        }
    }
}
