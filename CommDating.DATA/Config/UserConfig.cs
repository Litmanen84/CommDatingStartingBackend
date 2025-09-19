using CommDating.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommDating.DATA.Config
{
    internal class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.ToTable(nameof(User), u =>
            {
                u.HasCheckConstraint("CK_User_Username", "LEN(TRIM(Username)) >= 2");
                u.HasCheckConstraint("CK_User_CommunismLevel", "CommunismLevel BETWEEN 0 AND 5");
            });

            builder.Property(u => u.Username).IsRequired().HasMaxLength(50);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(50);
            builder.Property(u => u.Password).IsRequired().HasMaxLength(600);
            builder.Property(u => u.Description).HasMaxLength(500);
            builder.Property(u => u.BirthDate).IsRequired();
            builder.Property(u => u.CommunismLevel).IsRequired();
            builder.Property(u => u.CommunismType).HasMaxLength(20);
            builder.Property(u => u.ProfileImageUrl).HasMaxLength(200);

            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Username).IsUnique();
        }
    }
}
