using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Define table name
        builder.ToTable("Users");

        // Set primary key
        builder.HasKey(m => m.Id);

        // Configure properties
        builder.Property(m => m.FirstName)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(m => m.LastName)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(m => m.Email)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(m => m.Approved)
               .IsRequired();

        builder.Property(m => m.Rejected)
               .IsRequired();
        builder.Property(m => m.ActionedAt)
               .IsRequired(false);
        builder.Property(m => m.IsInstanceAdmin)
               .IsRequired();
        builder.Property(m => m.IsGlobalAdmin)
               .IsRequired();

        // Configure Created and LastModified properties to be handled as immutable and modifiable timestamps
        builder.Property(m => m.Created)
               .IsRequired()
               .ValueGeneratedOnAdd();

        builder.Property(m => m.LastModified)
               .IsRequired()
               .ValueGeneratedOnUpdate();

        // Optional: Add indexes for better query performance
        builder.HasIndex(m => m.Email)
               .IsUnique();
    }
}